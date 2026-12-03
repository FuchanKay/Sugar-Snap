using System;
using System.Collections.Generic;
namespace Scripts.Game;

public class GridPointer
{
    private readonly Dictionary<Coordinate, Grid> CoordToGrid = [];
    private readonly Dictionary<Directions, List<IObject>> ObjectsJustMoved = [];
    private int EnemyCount;

    public void Init()
    {
        CoordToGrid.Clear();
        ObjectsJustMoved.Clear();
        EnemyCount = 0;
    }

    public void SetGrid(Coordinate coord, Grid grid)
    {
        if (CoordToGrid.TryGetValue(coord, out Grid OldGrid)) {
            CoordToGrid.Remove(coord);
            if (OldGrid.Object is IEnemy) EnemyCount--;
        }
        grid.Object.Position = coord;
        if(grid.Object is IEnemy) EnemyCount++;

        grid.Tile.Position = coord;
        CoordToGrid[coord] = grid;
    }

    public void SetObject(Coordinate coord, IObject obj)
    {
        if (CoordToGrid.TryGetValue(coord, out Grid OldGrid) && OldGrid.Object is IEnemy)
        {
            EnemyCount--;
        }

        obj.Position = coord;
        if(obj is IEnemy) EnemyCount++;
        CoordToGrid[coord].Object = obj;
    }

    public void SetTile(Coordinate coord, ITile tile)
    {
        tile.Position = coord;
        CoordToGrid[coord].Tile = tile;
    }

    public Grid GetGrid(Coordinate coord)
    {
        if (!CoordToGrid.TryGetValue(coord, out var grid))
        {
            throw new ArgumentException("Grid could not be found");
        }
        return grid;
    }

    public IObject GetObject(Coordinate coord)
    {
        if (!CoordToGrid.TryGetValue(coord, out var grid))
        {
            throw new ArgumentException("Grid could not be found");
        }
        return grid.Object;
    }

    public ITile GetTile(Coordinate coord)
    {
        if (!CoordToGrid.TryGetValue(coord, out var grid))
        {
            throw new ArgumentException("Grid could not be found");
        }
        return grid.Tile;
    }

    public List<IObject> GetObjectPointers(ObjectIds id)
    {
        List<IObject> objectPointers = [];
        foreach (var kvp in CoordToGrid)
        {
            var grid = kvp.Value;
            if (grid.Object.Id == id)objectPointers.Add(grid.Object);
        }
        return objectPointers;
    }

    public List<ITile> GetTilePointers(TileIds id)
    {
        List<ITile> tilePointers = [];
        foreach (var kvp in CoordToGrid)
        {
            var grid = kvp.Value;
            if (grid.Tile.Id == id) tilePointers.Add(grid.Tile);
        }
        return tilePointers;    
    }

    public int GetEnemyCount()
    {
        return EnemyCount;
    }

    public IObject GetPlayer()
    {
        foreach (var kvp in CoordToGrid)
        {
            var coordToObj = kvp.Value.Object;
            if (coordToObj.Id == ObjectIds.Player) return coordToObj;
        }
        throw new ArgumentException("Player could not be found");
    }

    public Coordinate GetPlayerCoord()
    {
        foreach (var kvp in CoordToGrid)
        {
            var coordToObj = kvp.Value.Object;
            if (coordToObj.Id == ObjectIds.Player) return coordToObj.Position;
        }
        return Coordinate.Zero;
    }

    public void AddJustMovedObject(Directions direction, IObject obj)
    {
        if (!ObjectsJustMoved.ContainsKey(direction)) ObjectsJustMoved[direction] = [];
        ObjectsJustMoved[direction].Add(obj);
    }

    public Dictionary<Directions, List<IObject>> GetJustMovedObjects()
    {
        return ObjectsJustMoved;
    }

    public void ClearJustMovedObjects()
    {
        ObjectsJustMoved.Clear();
    }

    public GridPointer Clone()
    {
        var clone = new GridPointer();
        clone.Init();
        foreach (var kvp in CoordToGrid)
        {
            var coord = kvp.Key;
            var gridClone = kvp.Value.Clone();
            clone.SetGrid(coord, gridClone);
        }
        return clone;
    }

    public bool Equals(GridPointer other)
    {
        foreach (var kvp in CoordToGrid)
        {
            var coord = kvp.Key;
            var grid = kvp.Value;
            var otherGrid = other.GetGrid(coord);
            if (!grid.Equals(otherGrid)) return false;
        }
        return true;
    }
}