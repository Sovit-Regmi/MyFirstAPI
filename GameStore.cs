using System;
using MyFirstApi.Models;

namespace MyFirstApi;

public class GameStore
{
    public static  List<Game> Games = new List<Game>()
{
    new Game
    {
        Id = 1,
        Name = "GTA",
        ReleaseDate = new DateOnly(2022,03,05),
        CostPrice = 59.99m,
        OwnerId = "user1"
    },

    new Game
    {
        Id = 1,
        Name = "GTA",
        ReleaseDate = new DateOnly(2022,03,05),
        CostPrice = 59.99m,
        OwnerId = "user2"
    }
};

}
