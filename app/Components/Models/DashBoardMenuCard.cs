public class DashBoardMenuCard
{
	public string Title { get; set; }
<<<<<<< HEAD
	public string URL { get; set; }
	public string Icon { get; set; }
	public string DisplayValue { get; set; }

	public DashBoardMenuCard(string title, string displayValue, string url, string icon)
	{
		Title = title;
		DisplayValue = displayValue;
		URL = url;
		Icon = icon;
=======
	public string Role { get; set; } //farmers,buyers,all
	public string URL { get; set; }

	public DashBoardMenuCard(string title, string role, string url)
	{
		Title = title;
		Role = role;
		URL = url;
>>>>>>> fork/main
	}
}
