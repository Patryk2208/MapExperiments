using System.Text.Json;
using Microsoft.Data.Sqlite;
using NetTopologySuite;
using NetTopologySuite.Index.HPRtree;
using RoadAnalysis.Caching;

namespace RoadAnalysis.Algorithms;

public class GraphDatabase : IDisposable
{
    private readonly SqliteConnection _connection;
    
    private readonly string _pathToDb = Directory.GetCurrentDirectory() + 
                                        @"/../../../../../../cache/GraphRepresentation.db";

    public GraphDatabase()
    {
        if (!File.Exists(_pathToDb))
        {
            File.Create(_pathToDb).Close();
            _connection = new SqliteConnection($"Data Source={_pathToDb}");
            _connection.Open();
            InitializeDatabase();
            CreateDatabase();
            return;
        }
        _connection = new SqliteConnection($"Data Source={_pathToDb}");
        _connection.Open();
    }
    /*public GraphDatabase()
    {
        _connection = new SqliteConnection($"Data Source={_pathToDb}");
        _connection.Open();
    }*/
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
            "CREATE TABLE IF NOT EXISTS edges (id INTEGER PRIMARY KEY, StreetName TEXT, Dist REAL, Curve REAL)", _connection);
        createWaysTableCommand.ExecuteNonQuery();
    }

    public void InsertSingleNode(GraphNode node)
    {
        var command = new SqliteCommand(
            "INSERT INTO nodes (id, lat, lon) VALUES (@id, @lat, @lon)", _connection);
        
        //
        
        command.ExecuteNonQuery();
    }

    public void InsertSingleWay(GraphWay way)
    {
        var command = new SqliteCommand(
            "INSERT INTO ways (id, StreetName, node_ids) VALUES (@id, @StreetName, @node_ids)", _connection);
        
        //
        
        command.ExecuteNonQuery();
    }

    private void InsertNodesBatch(List<GraphNode> nodes)
    {
        using (var transaction = _connection.BeginTransaction())
        {
            var command = new SqliteCommand(
                "INSERT INTO nodes (id, lat, lon) VALUES (@id, @lat, @lon)", _connection, transaction);

            foreach (var node in nodes)
            {
                command.Parameters.Clear();
                
                //
                
                command.ExecuteNonQuery();
            }

            transaction.Commit();
        }
    }

    private void InsertWaysBatch(List<GraphWay> ways)
    {
        using (var transaction = _connection.BeginTransaction())
        {
            var command = new SqliteCommand(
                "INSERT INTO ways (id, StreetName, node_ids) VALUES (@id, @StreetName, @node_ids)", _connection, transaction);

            foreach (var way in ways)
            {
                command.Parameters.Clear();
                
                //
                
                command.ExecuteNonQuery();
            }

            transaction.Commit();
        }
    }

    private void CreateDatabase()
    {
        var nodesBatch = new List<GraphNode>();
        var waysBatch = new List<GraphWay>();
        var batchTreshold = 10000;
        
        var pragmaCommand = new SqliteCommand("PRAGMA synchronous=OFF", _connection);
        pragmaCommand.ExecuteNonQuery();
        
        var dropNodesIndexCommand = new SqliteCommand("DROP INDEX IF EXISTS idx_nodes_id", _connection);
        dropNodesIndexCommand.ExecuteNonQuery();
        var dropWaysIndexCommand = new SqliteCommand("DROP INDEX IF EXISTS idx_ways_id", _connection);
        dropWaysIndexCommand.ExecuteNonQuery();



        HPRtree<CustomNode> rTree = new();
        
        
        
        
        if (nodesBatch.Count > 0) InsertNodesBatch(nodesBatch);
        if (waysBatch.Count > 0) InsertWaysBatch(waysBatch);
        
        var createNodesIndexCommand = new SqliteCommand("CREATE INDEX idx_nodes_id ON nodes (id)", _connection);
        createNodesIndexCommand.ExecuteNonQuery();
        var createWaysIndexCommand = new SqliteCommand("CREATE INDEX idx_ways_id ON ways (id)", _connection);
        createWaysIndexCommand.ExecuteNonQuery();
        
        pragmaCommand = new SqliteCommand("PRAGMA synchronous=NORMAL", _connection);
        pragmaCommand.ExecuteNonQuery();
    }

    public GraphNode GetNode(long id)
    {
        var command = new SqliteCommand("SELECT * FROM nodes WHERE id = @id", _connection);
        command.Parameters.AddWithValue("@id", id);

        using (var reader = command.ExecuteReader())
        {
            if (reader.Read())
            {
                //return new GraphNode(reader.GetInt64(0),reader.GetFloat(1), reader.GetFloat(2));
            }
        }
        throw new Exception();
    }

    public GraphWay GetWay(int id)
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
                //return new GraphWay(reader.GetInt64(0), name, nodeList!);
            }
        }
        throw new Exception();
    }

    public List<GraphWay> GetWayByName(string streetName)
    {
        var command = new SqliteCommand("SELECT * FROM ways WHERE StreetName = @StreetName", _connection);
        command.Parameters.AddWithValue("@StreetName", streetName);
        
        var res = new List<GraphWay>();
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                var nodeList = JsonSerializer.Deserialize<List<long>>(reader.GetString(2));
                if(nodeList is null) throw new Exception();
                var name = reader.GetString(1);
                //res.Add(new GraphWay(reader.GetInt64(0), name, nodeList!));
            }
        }
        return res;
    }
    
    public void Dispose()
    {
        _connection.Close();
    }
}