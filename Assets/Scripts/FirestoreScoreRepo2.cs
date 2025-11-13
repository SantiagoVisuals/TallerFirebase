using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Firestore;

public class FirestoreScoreRepo2
{
    private readonly FirebaseFirestore _db;
    private readonly CollectionReference _col;

    public FirestoreScoreRepo2(string collectionName = "highscores")
    {
        _db = FirebaseFirestore.DefaultInstance;
        _col = _db.Collection(collectionName);
    }

    [FirestoreData]
    public class ScoreRow
    {
        [FirestoreProperty] public string name { get; set; } = "Player";
        [FirestoreProperty] public int score { get; set; } = 0;
        [FirestoreProperty] public Timestamp createdAt { get; set; } = Timestamp.FromDateTime(DateTime.UtcNow);
    }

    public async Task AddAsync(string playerName, int score)
    {
        var row = new ScoreRow
        {
            name = string.IsNullOrWhiteSpace(playerName) ? "Player" : playerName.Trim(),
            score = score,
            createdAt = Timestamp.FromDateTime(DateTime.UtcNow)
        };
        await _col.AddAsync(row);
    }

    public async Task<List<ScoreRow>> TopAsync(int limit = 10)
    {
        var snap = await _col
            .OrderByDescending("score")
            .Limit(limit)
            .GetSnapshotAsync();

        var list = new List<ScoreRow>();
        foreach (var doc in snap.Documents)
            list.Add(doc.ConvertTo<ScoreRow>());
        return list;
    }


}
