using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using OsmSharp;
using OsmSharp.Streams;
using Microsoft.Data.Sqlite;


namespace RoadAnalysis.Caching;

/*
public class MainPBFDataStructure
{
    public ConcurrentDictionary<long, CustomWay> WayCollection = new();
    public ConcurrentDictionary<long, CustomNode> NodeCollection = new();
    //public ConcurrentDictionary<long, Relation> RelationCollection = new();

    public MainPBFDataStructure(PBFOsmStreamSource source)
    {
        var existsWay = File.Exists(_pathToJsons + @"Way.json");
        var existsNode = File.Exists(_pathToJsons + @"Node.json");
        //Console.WriteLine($"{_pathToJsons}, {existsWay}, {existsNode}");
        CreateCollections(source, existsWay, existsNode);
        SerializeCollections(existsWay, existsNode);
        DeserializeNodes();
        DeserializeWays();
    }
    
    private string _pathToJsons = Directory.GetCurrentDirectory() + @"/cache/";

    public void SerializeCollections(bool existsWay, bool existsNode)
    {
        if (existsNode && existsWay) return;
        var opt = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        if(!existsNode)
        {
            var wayJson = JsonSerializer.Serialize(WayCollection, opt);
            WriteSerialized(_pathToJsons + @"Way.json", wayJson, existsWay);
        }
        if (!existsNode)
        {
            var nodeJson = JsonSerializer.Serialize(NodeCollection, opt);
            WriteSerialized(_pathToJsons + @"Node.json", nodeJson, existsNode);
        }
        //string RelationJSON = JsonSerializer.Serialize(RelationCollection, opt);
        //WriteSerialized(_pathToJsons + @"Relation.json", RelationJSON);
    }

    private void WriteSerialized(string path, string json, bool exists)
    {
        if (!exists)
        {
            File.Create(path).Close();
        }
        using var fw = File.OpenWrite(path);
        using var sw = new StreamWriter(fw);
        sw.Write(json);
    }

    private void ReadSerialized(string path, out string json)
    {
        using var fw = File.OpenRead(path);
        using var sw = new StreamReader(fw);
        json = sw.ReadToEnd();
    }
    
    public void DeserializeWays()
    {
        ReadSerialized($"{_pathToJsons}Way.json", out string json);
        WayCollection = (ConcurrentDictionary<long, CustomWay>)JsonSerializer.Deserialize(json, typeof(ConcurrentDictionary<long, CustomWay>)) ?? throw new InvalidOperationException();
    }

    public void DeserializeNodes()
    {
        ReadSerialized($"{_pathToJsons}Node.json", out string json);
        NodeCollection = (ConcurrentDictionary<long, CustomNode>)JsonSerializer.Deserialize(json, typeof(ConcurrentDictionary<long, CustomNode>)) ?? throw new InvalidOperationException();
    }
    
    private void CreateCollections(PBFOsmStreamSource source, bool isWay, bool isNode)
    {
        if (isWay && isNode) return;
        foreach (var entry in source)
        {
            if (entry is Node node && !isNode)
            {
                var cN = new CustomNode(node);
                NodeCollection.AddOrUpdate(cN.Id, cN, (key, oldValue) => cN);
            }

            else if (entry is Way way && !isWay)
            {
                var cW = new CustomWay(way);
                WayCollection.AddOrUpdate(cW.Id, cW, (key, oldValue) => cW);
            }
            else if (typeof(Relation).IsAssignableFrom(entry.GetType()))
            {
                var cR = (Relation)entry;
                RelationCollection.AddOrUpdate((long)cR.Id, cR, (key, oldValue) => cR);
            }
        }
    }
}
*/

public class Database : IDisposable
{
    private readonly SqliteConnection _connection;
    
    private readonly string _pathToDb = Directory.GetCurrentDirectory() + 
                                        @"/../../../../../../cache/WarsawNodesWaysOptimized.db";

    public Database(PBFOsmStreamSource source)
    {
        if (!File.Exists(_pathToDb))
        {
            File.Create(_pathToDb).Close();
            _connection = new SqliteConnection($"Data Source={_pathToDb}");
            _connection.Open();
            InitializeDatabase();
            CreateDatabase(source);
            return;
        }
        _connection = new SqliteConnection($"Data Source={_pathToDb}");
        _connection.Open();
    }

    public Database()
    {
        _connection = new SqliteConnection($"Data Source={_pathToDb}");
        _connection.Open();
    }
    private void InitializeDatabase()
    {
        var pragmaCommand = new SqliteCommand("PRAGMA journal_mode=WAL", _connection);
        pragmaCommand.ExecuteNonQuery();
        
        // Create nodes table
        var createNodesTableCommand = new SqliteCommand(
            "CREATE TABLE IF NOT EXISTS nodes (id INTEGER PRIMARY KEY, lat REAL, lon REAL)", _connection);
        createNodesTableCommand.ExecuteNonQuery();

        // Create ways table
        var createWaysTableCommand = new SqliteCommand(
            "CREATE TABLE IF NOT EXISTS ways (id INTEGER PRIMARY KEY, StreetName TEXT, node_ids TEXT)", _connection);
        createWaysTableCommand.ExecuteNonQuery();
    }

    public void InsertSingleNode(CustomNode node)
    {
        var command = new SqliteCommand(
            "INSERT INTO nodes (id, lat, lon) VALUES (@id, @lat, @lon)", _connection);
        command.Parameters.AddWithValue("@id", node.Id);
        command.Parameters.AddWithValue("@lat", node.Lat);
        command.Parameters.AddWithValue("@lon", node.Lon);
        command.ExecuteNonQuery();
    }

    public void InsertSingleWay(CustomWay way)
    {
        var command = new SqliteCommand(
            "INSERT INTO ways (id, StreetName, node_ids) VALUES (@id, @StreetName, @node_ids)", _connection);
        command.Parameters.AddWithValue("@id", way.Id);
        command.Parameters.AddWithValue("@StreetName", way.Name);
        var ser = JsonSerializer.Serialize(way.WayNodes);
        //Console.WriteLine(ser);
        command.Parameters.AddWithValue("@node_ids", ser);
        command.ExecuteNonQuery();
    }

    private void InsertNodesBatch(List<CustomNode> nodes)
    {
        using (var transaction = _connection.BeginTransaction())
        {
            var command = new SqliteCommand(
                "INSERT INTO nodes (id, lat, lon) VALUES (@id, @lat, @lon)", _connection, transaction);

            foreach (var node in nodes)
            {
                command.Parameters.Clear();
                command.Parameters.AddWithValue("@id", node.Id);
                command.Parameters.AddWithValue("@lat", node.Lat);
                command.Parameters.AddWithValue("@lon", node.Lon);
                command.ExecuteNonQuery();
            }

            transaction.Commit();
        }
    }

    private void InsertWaysBatch(List<CustomWay> ways)
    {
        using (var transaction = _connection.BeginTransaction())
        {
            var command = new SqliteCommand(
                "INSERT INTO ways (id, StreetName, node_ids) VALUES (@id, @StreetName, @node_ids)", _connection, transaction);

            foreach (var way in ways)
            {
                command.Parameters.Clear();
                command.Parameters.AddWithValue("@id", way.Id);
                command.Parameters.AddWithValue("@StreetName", way.Name);
                var ser = JsonSerializer.Serialize(way.WayNodes);
                //Console.WriteLine(ser);
                command.Parameters.AddWithValue("@node_ids", ser);
                command.ExecuteNonQuery();
            }

            transaction.Commit();
        }
    }

    private void CreateDatabase(PBFOsmStreamSource source)
    {
        var nodesBatch = new List<CustomNode>();
        var waysBatch = new List<CustomWay>();
        var batchTreshold = 10000;
        
        var pragmaCommand = new SqliteCommand("PRAGMA synchronous=OFF", _connection);
        pragmaCommand.ExecuteNonQuery();
        
        var dropNodesIndexCommand = new SqliteCommand("DROP INDEX IF EXISTS idx_nodes_id", _connection);
        dropNodesIndexCommand.ExecuteNonQuery();
        var dropWaysIndexCommand = new SqliteCommand("DROP INDEX IF EXISTS idx_ways_id", _connection);
        dropWaysIndexCommand.ExecuteNonQuery();
        
        foreach (var entry in source)
        {
            if (entry is Node node)
            {
                var cN = new CustomNode(node);
                nodesBatch.Add(cN);
            }
            else if (entry is Way way)
            {
                var cW = new CustomWay(way);
                waysBatch.Add(cW);
            }
            if (nodesBatch.Count >= batchTreshold)
            {
                InsertNodesBatch(nodesBatch);
                nodesBatch.Clear();
            }
            if (waysBatch.Count >= batchTreshold)
            {
                InsertWaysBatch(waysBatch);
                waysBatch.Clear();
            }
        }
        if (nodesBatch.Count > 0) InsertNodesBatch(nodesBatch);
        if (waysBatch.Count > 0) InsertWaysBatch(waysBatch);
        
        var createNodesIndexCommand = new SqliteCommand("CREATE INDEX idx_nodes_id ON nodes (id)", _connection);
        createNodesIndexCommand.ExecuteNonQuery();
        var createWaysIndexCommand = new SqliteCommand("CREATE INDEX idx_ways_id ON ways (id)", _connection);
        createWaysIndexCommand.ExecuteNonQuery();
        
        pragmaCommand = new SqliteCommand("PRAGMA synchronous=NORMAL", _connection);
        pragmaCommand.ExecuteNonQuery();
    }

    public CustomNode GetNode(long id)
    {
        var command = new SqliteCommand("SELECT * FROM nodes WHERE id = @id", _connection);
        command.Parameters.AddWithValue("@id", id);

        using (var reader = command.ExecuteReader())
        {
            if (reader.Read())
            {
                return new CustomNode(reader.GetInt64(0),reader.GetFloat(1), reader.GetFloat(2));
            }
        }
        throw new Exception();
    }

    public CustomWay GetWay(int id)
    {
        var command = new SqliteCommand("SELECT * FROM ways WHERE id = @id", _connection);
        command.Parameters.AddWithValue("@id", id);

        using (var reader = command.ExecuteReader())
        {
            if (reader.Read())
            {
                var nodeList = JsonSerializer.Deserialize<List<long>>(reader.GetString(2));
                if(nodeList is null) throw new Exception();
                var name = reader.GetString(1);
                return new CustomWay(reader.GetInt64(0), name, nodeList!);
            }
        }
        throw new Exception();
    }

    public List<CustomWay> GetWayByName(string streetName)
    {
        var command = new SqliteCommand("SELECT * FROM ways WHERE StreetName = @StreetName", _connection);
        command.Parameters.AddWithValue("@StreetName", streetName);
        
        var res = new List<CustomWay>();
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                var nodeList = JsonSerializer.Deserialize<List<long>>(reader.GetString(2));
                if(nodeList is null) throw new Exception();
                var name = reader.GetString(1);
                res.Add(new CustomWay(reader.GetInt64(0), name, nodeList!));
            }
        }
        return res;
    }
    
    public void Dispose()
    {
        _connection.Close();
    }
}