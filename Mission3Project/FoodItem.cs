namespace Mission3Project;
// this thingy makes the foods!
public class FoodItem
{
    // these are our variables!
    public string Name { get; set; }
    public string Category { get; set; }
    public int Quantity { get; set; }
    public DateTime ExpirationDate { get; set; }
    
    public FoodItem(string name, string category, int quantity, DateTime expirationDate)
    {
        //this is our constructor buckaroo
        Name = name;
        Category = category;
        Quantity = quantity;
        ExpirationDate = expirationDate;
    }
}