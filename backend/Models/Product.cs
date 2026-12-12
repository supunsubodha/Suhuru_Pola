namespace Backend.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

public class Product
{
    public int ProductId { get; set; }
    public string OwnerId { get; set; }
    public User? Owner { get; set; }

    public string ProductName { get; set; } = string.Empty;
    public string ProductCategory { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string TypeOfMeasurement { get; set; } = string.Empty;
    public decimal Quantity { get; set; }

    public decimal BasePrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public User? CurrentBidder { get; set; }

    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    // Entity framework can't store Stack data structures directly,So what did here is first created a list of Bids in way Entity Framework can understand.
    public ICollection<Bid> Bids { get; set; } = new List<Bid>();

    // But in our solution the dataset should perform as Stack, So I converted the Bids list into stack using GetBidsStack method. 
    public Stack<Bid> GetBidStack()
    {
        return new Stack<Bid>(Bids.OrderBy(b => b.BidedAt));
    }
    // Important! If you going to alter this part of code, Remember when you inserting new items to data set, you should insert them to the Bids list and only read from GetBidsStack. Because Entity Framework will only track changes to the Bids list, not the BidsStack.
}