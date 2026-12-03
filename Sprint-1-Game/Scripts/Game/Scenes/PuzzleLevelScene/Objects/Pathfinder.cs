using System.Collections.Generic;
using System;

namespace Scripts.Game;

public class Pathfinder()
{
    public static Coordinate FindNextPointTowardsPlayer(GridPointer gridPointer, Coordinate enemyCoord)
    {
        var nullCoord = new Coordinate
        {
            X = -1,
            Y = -1
        };
        Coordinate nextPoint = nullCoord;
        var playerCoord = gridPointer.GetPlayerCoord();
        var startingNeighbors = GetValidNeighbors(gridPointer, enemyCoord);
        if (startingNeighbors.Contains(playerCoord)) return nullCoord;

        var coordinateQueue = new Queue<Coordinate>();
        var nextMove = new Dictionary<Coordinate, Coordinate>();
        var visitedCoords = new HashSet<Coordinate> { enemyCoord };
        coordinateQueue.Enqueue(enemyCoord);

        while (coordinateQueue.Count > 0 && nextPoint == nullCoord)
        {
            nextPoint = SearchNeighborsOfCurrentCoord(coordinateQueue, visitedCoords, nextMove, gridPointer, playerCoord, enemyCoord);
        }
        return nextPoint;
    }

    private static Coordinate SearchNeighborsOfCurrentCoord(Queue<Coordinate> coordinateQueue, HashSet<Coordinate> visitedCoords, Dictionary<Coordinate, Coordinate> nextMove, GridPointer gridPointer, Coordinate playerCoord, Coordinate enemyCoord)
    {
        var current = coordinateQueue.Dequeue();
        List<Coordinate> neighbors = GetValidNeighbors(gridPointer, current);
        foreach (var next in neighbors)
        {
            if (!visitedCoords.Add(next)) continue;

            if (current.X == enemyCoord.X && current.Y == enemyCoord.Y)
            {
                nextMove[next] = next;
            }
            else
            {
                nextMove[next] = nextMove[current];
            }

            if (next.X == playerCoord.X && next.Y == playerCoord.Y) return nextMove[next];
            coordinateQueue.Enqueue(next);
        }
        return new Coordinate { X = -1, Y = -1 };
    }

    public static List<Directions> GetValidDirections(GridPointer gridPointer, Coordinate coord)
    {
        List<Directions> directions = [Directions.North, Directions.East, Directions.South, Directions.West];
        List<Directions> validDirections = [];
        foreach (var direction in directions)
        {
            var targetCoord = coord + Coordinate.ToCoordinate(direction);
            var targetGrid = gridPointer.GetGrid(targetCoord);
            if (CanMove(targetGrid))
            {
                validDirections.Add(direction);
            }
        }
        return validDirections;
    }

    public static bool CanMove(Grid destinationGrid)
    {
        var destinationTile = destinationGrid.Tile;
        var isDestinationEmpty = destinationGrid.Object.Id == ObjectIds.Empty;

        return destinationTile is IWalkable && destinationTile.Id != TileIds.Lava && isDestinationEmpty;
    }

    private static List<Coordinate> GetValidNeighbors(GridPointer gridPointer, Coordinate coord)
    {
        List<Directions> directions = [Directions.North, Directions.East, Directions.South, Directions.West];
        List<Coordinate> validCoordinates = [];
        foreach (var direction in directions)
        {
            var targetCoord = coord + Coordinate.ToCoordinate(direction);
            var targetGrid = gridPointer.GetGrid(targetCoord);
            if (CanMoveTowardPlayer(targetGrid))
            {
                validCoordinates.Add(targetCoord);
            }
        }
        return validCoordinates;
    }

    public static bool CanMoveTowardPlayer(Grid destinationGrid)
    {
        var destinationTile = destinationGrid.Tile;
        var isDestinationEmpty = destinationGrid.Object.Id == ObjectIds.Empty || destinationGrid.Object.Id == ObjectIds.Player;

        return destinationTile is IWalkable && isDestinationEmpty;
    }

    public static Coordinate GetPlayerCoord(GridPointer gridPointer, Coordinate coord)
    {
        var northCoord = coord + Coordinate.North;
        var eastCoord = coord + Coordinate.East;
        var southCoord = coord + Coordinate.South;
        var westCoord = coord + Coordinate.West;

        coord += Coordinate.North * Convert.ToInt32(gridPointer.GetObject(northCoord).Id == ObjectIds.Player);
        coord += Coordinate.East * Convert.ToInt32(gridPointer.GetObject(eastCoord).Id == ObjectIds.Player);
        coord += Coordinate.South * Convert.ToInt32(gridPointer.GetObject(southCoord).Id == ObjectIds.Player);
        coord += Coordinate.West * Convert.ToInt32(gridPointer.GetObject(westCoord).Id == ObjectIds.Player);

        return coord;
    }

    public static Coordinate GetNextObjectCoord(GridPointer gridPointer, Coordinate coord, Directions direction)
    {
        var dirCoord = coord + Coordinate.ToCoordinate(direction);
        var dirGrid = gridPointer.GetGrid(dirCoord);

        while (dirGrid.Object.Id == ObjectIds.Empty)
        {
            dirCoord += Coordinate.ToCoordinate(direction);
            dirGrid = gridPointer.GetGrid(dirCoord);
        }

        return dirCoord;
    }
}