using com.datajets.sql;
using System;

namespace com.datajets.sql.sqlserver {

internal class SqlServerDriver: Driver {
	internal SqlServerDriver() {
		
	}
	
	public Connection connect(string url, string username, string password) {
		try {
			string conString = "user id=" + username + ";password=" + password + ";"; 
			conString += url;
			SqlServerConnection con = new SqlServerConnection(url);
			return con;
		} catch(Exception) {
			throw new DriverNotFoundException();
		}
	}
	
	public Connection connect(string url) {
		try {
			string conString = url;
			SqlServerConnection con = new SqlServerConnection(url);
			return con;
		} catch(Exception) {
			throw new DriverNotFoundException();
		}
	}
}
}
