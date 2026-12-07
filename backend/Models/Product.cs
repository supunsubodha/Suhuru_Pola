namespace Backend.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

public class Product
{
    public int ProductId { get; set; }
    public User ProductOwnder { get; set; }
    public string ProductName { get; set; }
    public string ProductCategory { get; set; }
    public string Location { get; set; }
    public decimal BasePrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public string CurrentBidder { get; set; }
    public DateTime CreatedAt { get; set; }

    // Entity framework can't store Stack data structures directly,So what did here is first created a list of Bids in way Entity Framework can understand.
    public ICollection<Bid> Bids { get; set; } = new List<Bid>();

    // But in our solution the dataset should perform as Stack, So I converted the Bids list into stack called BidsStack. [NotMapped] will tell Entity Framework to ignore this property when mapping to the database.
    [NotMapped]
    public Stack<Bid> BidsStack => new Stack<Bid>(Bids.OrderBy(b => b.BidedAt));

    // Important! If you going to alter this part of code, Remember when you inserting new items to data set, you should insert them to the Bids list and only read from BidsStack. Because Entity Framework will only track changes to the Bids list, not the BidsStack.
}