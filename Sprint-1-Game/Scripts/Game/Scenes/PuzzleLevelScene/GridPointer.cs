using System;
using System.Collections.Generic;
namespace Scripts.Game;

public class GridPointer
{
    private readonly Dictionary<Coordinate, Grid> CoordToGrid = [];
    private readonly Dictionary<ObjectIds, List<IObject>> ObjectReferences = [];
    private readonly Dictionary<TileIds, List<ITile>> TileReferences = [];
    private readonly Dictionary<Directions, List<IObject>> ObjectsJustMoved = [];
    private int EnemyCount;

    public void Init()
    {
        foreach (var id in Enum.GetValues<ObjectIds>())
        {
            ObjectReferences.TryAdd(id, []);
        }
        foreach (var id in Enum.GetValues<TileIds>())
        {
            TileReferences.TryAdd(id, []);
        }
        EnemyCount = 0;
    }

    public void SetGrid(Coordinate coord, Grid grid)
    {
        if (CoordToGrid.TryGetValue(coord, out var oldGrid))
        {
            var oldObjPointer = ObjectReferences[oldGrid.Object.Id];
            var oldTilePointer = TileReferences[oldGrid.Tile.Id];

            oldObjPointer.Remove(GetObject(coord));
            oldTilePointer.Remove(GetTile(coord));
            CoordToGrid.Remove(coord);

            if (oldGrid.Object is IEnemy) EnemyCount--;
        }

        var newObjPointers = ObjectReferences[grid.Object.Id];
        var newTilePointers = TileReferences[grid.Tile.Id];

        grid.Object.Position = coord;
        grid.Tile.Position = coord;
        newObjPointers.Add(grid.Object);
        newTilePointers.Add(grid.Tile);
        CoordToGrid[coord] = grid;

        if (grid.Object is IEnemy) EnemyCount++;
    }

    public void SetObject(Coordinate coord, IObject obj)
    {
        var gridToSetObj = CoordToGrid[coord];
        var oldObjPointers = ObjectReferences[gridToSetObj.Object.Id];
        oldObjPointers.Remove(GetObject(coord));
        if (gridToSetObj.Object is IEnemy) EnemyCount--;

        var newObjPointers = ObjectReferences[obj.Id];
        obj.Position = coord;
        newObjPointers.Add(obj);
        if (obj is IEnemy) EnemyCount++;

        CoordToGrid[coord].Object = obj;
    }

    public void SetTile(Coordinate coord, ITile tile)
    {
        var gridToSetTile = CoordToGrid[coord];
        var oldTilePointers = TileReferences[gridToSetTile.Tile.Id];
        oldTilePointers.Remove(GetTile(coord));

        var newTilePointers = TileReferences[tile.Id];
        tile.Position = coord;
        newTilePointers.Add(tile);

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
        return [.. ObjectReferences[id]];
    }

    public List<ITile> GetTilePointers(TileIds id)
    {
        return [.. TileReferences[id]];
    }

    public IObject GetPlayer()
    {
        var playerPointers = ObjectReferences[ObjectIds.Player];
        foreach (var coordToObj in playerPointers)
        {
            return coordToObj;
        }
        throw new ArgumentException("Player could not be found");
    }

    public Coordinate GetPlayerCoord()
    {
        var playerPointers = ObjectReferences[ObjectIds.Player];
        foreach (var coordToObj in playerPointers)
        {
            return coordToObj.Position;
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

    public int GetEnemyCount()
    {
        return EnemyCount;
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