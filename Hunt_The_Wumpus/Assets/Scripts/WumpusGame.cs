using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System.Text;

public class WumpusGame : MonoBehaviour
{
    class Room
    {
        public int id;
        public List<int> neighbors = new();
        public bool hasWumpus, hasPit, hasBats;
    }

    Dictionary<int, Room> cave = new();
    System.Random rng = new();

    int playerRoom;
    int arrows = 5;
    bool gameOver = false;
    string _endgameMessage = string.Empty;

    void Start()
    {
        CreateCave();
        PlaceHazards();
        playerRoom = GetSafeRoom();
    }

    #region Public API (UI calls these)

    public void Move(int target)
    {
        if (gameOver) return;

        if (!cave[playerRoom].neighbors.Contains(target))
            return;

        playerRoom = target;
        ResolveRoom();
    }

    public void Shoot(List<int> path)
    {
        if (gameOver) return;

        arrows--;
        int arrowRoom = playerRoom;

        foreach (int step in path)
        {
            int next = cave[arrowRoom].neighbors.Contains(step)
                ? step
                : cave[arrowRoom].neighbors[rng.Next(3)];

            arrowRoom = next;

            if (cave[arrowRoom].hasWumpus)
            {
                gameOver = true;
                _endgameMessage = "You killed the Wumpus! YOU WIN!";
                return;
            }
        }

        MoveWumpus();

        if (arrows <= 0)
        {
            gameOver = true;
            _endgameMessage = "Out of arrows!";
        }
    }

    public string GetStatusText()
    {
        StringBuilder sb = new();

        if (gameOver)
        {
            sb.AppendLine("GAME OVER");
            sb.AppendLine(_endgameMessage);
            return sb.ToString();
        }

        Room room = cave[playerRoom];

        sb.AppendLine($"You are in room {playerRoom}");
        sb.AppendLine($"Tunnels lead to: {string.Join(", ", room.neighbors)}");
        sb.AppendLine($"Arrows left: {arrows}");
        sb.AppendLine();

        foreach (int n in room.neighbors)
        {
            if (cave[n].hasWumpus) sb.AppendLine("You smell a terrible stench!");
            if (cave[n].hasPit) sb.AppendLine("You feel a cold breeze...");
            if (cave[n].hasBats) sb.AppendLine("You hear flapping wings.");
        }

        return sb.ToString();
    }

    #endregion

    #region Game Logic

    void ResolveRoom()
    {
        Room r = cave[playerRoom];

        if (r.hasPit)
        {
            gameOver = true;
            _endgameMessage = "You fall into a pit!";
        }
        else if (r.hasWumpus)
        {
            gameOver = true;
            _endgameMessage = "The Wumpus eats you!";
        }
        else if (r.hasBats)
        {
            playerRoom = rng.Next(20);
            ResolveRoom();
        }
    }

    void MoveWumpus()
    {
        Room w = cave.Values.First(r => r.hasWumpus);
        w.hasWumpus = false;

        int newRoom = w.neighbors[rng.Next(3)];
        cave[newRoom].hasWumpus = true;

        if (newRoom == playerRoom)
        {
            gameOver = true;
            _endgameMessage = "The Wumpus moved into your room!";
        }
    }

    void CreateCave()
    {
        int[,] connections = {
            {1,2,5},{0,3,7},{0,4,6},{1,4,9},{2,3,11},
            {0,8,14},{2,10,15},{1,8,16},{5,7,9},
            {3,8,10},{6,9,11},{4,10,12},{11,13,18},
            {12,14,17},{5,13,19},{6,16,19},{7,15,17},
            {13,16,18},{12,17,19},{14,15,18}
        };

        for (int i = 0; i < 20; i++)
        {
            cave[i] = new Room { id = i };
            for (int j = 0; j < 3; j++)
                cave[i].neighbors.Add(connections[i, j]);
        }
    }

    void PlaceHazards()
    {
        Place("Wumpus");
        Place("Pit", 2);
        Place("Bats", 2);
    }

    void Place(string type, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            int r;
            do { r = rng.Next(20); }
            while (cave[r].hasWumpus || cave[r].hasPit || cave[r].hasBats);

            if (type == "Wumpus") cave[r].hasWumpus = true;
            if (type == "Pit") cave[r].hasPit = true;
            if (type == "Bats") cave[r].hasBats = true;
        }
    }

    int GetSafeRoom()
    {
        int r;
        do { r = rng.Next(20); }
        while (cave[r].hasPit || cave[r].hasWumpus || cave[r].hasBats);
        return r;
    }

    #endregion
}
