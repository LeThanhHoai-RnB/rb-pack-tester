using System; using System.Linq; using MongoDB.Driver; using MongoDB.Bson;
class P { static void Main(){
  var db = new MongoClient("mongodb://localhost:27017").GetDatabase("TestDB");
  var c = db.GetCollection<BsonDocument>("SystemConfig");
  foreach (var d in c.Find(new BsonDocument()).ToList()) Console.WriteLine(d.ToJson());
}}
