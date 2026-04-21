using System;
using MyFirstApi.Models;

namespace MyFirstApi;

public class OrderStore
{
    public static List<Order> Orders { get; set; } = new List<Order>();

}
