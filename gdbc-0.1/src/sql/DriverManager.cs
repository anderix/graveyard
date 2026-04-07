using com.datajets.sql.sqlserver;
using com.datajets.sql.oledb;

namespace com.datajets.sql {

public class DriverManager {
	private static Driver driver = null;
	private static Connection con = null;

	public static void useDriver(Drivers driverType) {
		switch (driverType.toString()) {
			case "SqlServer":
				driver = new SqlServerDriver();
				break;
			case "OleDb":
				driver = new OleDbDriver();
				break;
			default:
				throw new DriverNotFoundException();
		}
	}

	public static Connection getConnection(string url) {
		con = driver.connect(url);
		return con;
	}

	public static Connection getConnection(string url, string username, string password) {
		con = driver.connect(url, username, password);
		return con;
	}

}

}
