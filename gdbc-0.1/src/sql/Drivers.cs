namespace com.datajets.sql {

public class Drivers {
	public static Drivers SQLSERVER = new Drivers("SqlServer");
	public static Drivers OLEDB = new Drivers("OleDb");

	private string name;

	private Drivers(string name) { this.name = name; }

	public string toString() { return name; }
}

}