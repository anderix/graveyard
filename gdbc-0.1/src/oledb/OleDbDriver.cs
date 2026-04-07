using com.datajets.sql;
using System;

namespace com.datajets.sql.oledb {

internal class OleDbDriver: Driver {
	internal OleDbDriver() {
		
	}
	
	public Connection connect(string url, string username, string password) {
		try {
			string conString = "user id=" + username + ";password=" + password + ";"; 
			conString += url;
			OleDbConnection con = new OleDbConnection(url);
			return con;
		} catch(Exception) {
			throw new DriverNotFoundException();
		}
	}
	
	public Connection connect(string url) {
		try {
			string conString = url;
			OleDbConnection con = new OleDbConnection(url);
			return con;
		} catch(Exception) {
			throw new DriverNotFoundException();
		}
	}
}

}
