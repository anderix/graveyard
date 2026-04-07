//using com.datajets;
using com.datajets.sql;
using System.Data.SqlClient;
using System.Data;
using System;

namespace com.datajets.sql.sqlserver {

internal class SqlServerStatement : Statement {
	internal SqlDataAdapter internalDataAdapter = null;
	internal SqlServerConnection con = null;
	private string sql;
//	private SqlBuilder sqlBuilder;

	internal SqlServerStatement(SqlServerConnection con) {
		this.con = con;
	}

	internal SqlServerStatement(SqlServerConnection con, string sql) {
		this.con = con;
		this.sql = sql;
	}

//	internal SqlServerStatement(SqlServerConnection con, SqlBuilder sqlBuilder) {
//		this.con = con;
//		this.sqlBuilder = sqlBuilder;
//	}

	public void close() {
		internalDataAdapter = null;
	}
	
	public ResultSet executeQuery() {
		if ( sql != null ) {
			return executeQuery(sql);
//		} else if ( sqlBuilder != null ) {
//			return executeQuery(sqlBuilder);
		} else {
			throw new SQLException("No SQL to execute");
		}
	}
	
	public ResultSet executeQuery(string sql) {
		try {
			SqlCommand cmd;
			if ( con.getAutoCommit() ) {
				cmd = new SqlCommand(sql, con.getInternalConnection());
			} else {
				cmd = new SqlCommand(sql, con.getInternalConnection(), con.getInternalTransaction());
			}
			internalDataAdapter = new SqlDataAdapter(cmd);
			SqlServerResultSet resultSet = new SqlServerResultSet(this);
			return resultSet;
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

//	public ResultSet executeQuery(SqlBuilder sqlBuilder) {
//		return executeQuery(sqlBuilder.selectStatement());
//	}
		
	public int executeUpdate() {
		if ( sql != null ) {
			return executeUpdate(sql);
//		} else if ( sqlBuilder != null ) {
//			return executeUpdate(sqlBuilder);
		} else {
			throw new SQLException("No SQL to execute");
		}
	}
	
	public int executeUpdate(string sql) {
		try {
			SqlCommand cmd;
			if ( con.getAutoCommit() ) {
				cmd = new SqlCommand(sql, con.getInternalConnection());
			} else {
				cmd = new SqlCommand(sql, con.getInternalConnection(), con.getInternalTransaction());
			}
			cmd.CommandType = CommandType.Text;
			int numRows = cmd.ExecuteNonQuery();
			return numRows;
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

//	public int executeUpdate(SqlBuilder sqlBuilder) {
//		return executeUpdate(sqlBuilder.updateStatement());
//	}

	public int executeInsert() {
		if ( sql != null ) {
			return executeInsert(sql);
//		} else if ( sqlBuilder != null ) {
//			return executeInsert(sqlBuilder);
		} else {
			throw new SQLException("No SQL to execute");
		}
	}
	
	public int executeInsert(string sql) {
		try {
			sql += "\n SELECT @@IDENTITY";
			SqlCommand cmd;
			if ( con.getAutoCommit() ) {
				cmd = new SqlCommand(sql, con.getInternalConnection());
			} else {
				cmd = new SqlCommand(sql, con.getInternalConnection(), con.getInternalTransaction());
			}
			cmd.CommandType = CommandType.Text;
			object ridiculous = cmd.ExecuteScalar();
			int id = Int32.Parse(ridiculous.ToString());
			return id;
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

//	public int executeInsert(SqlBuilder sqlBuilder) {
//		return executeInsert(sqlBuilder.insertStatement());
//	}

	public int executeDelete() {
		if ( sql != null ) {
			return executeDelete(sql);
//		} else if ( sqlBuilder != null ) {
//			return executeDelete(sqlBuilder);
		} else {
			throw new SQLException("No SQL to execute");
		}
	}
	
	public int executeDelete(string sql) {
		return executeUpdate(sql);
	}
	
//	public int executeDelete(SqlBuilder sqlBuilder) {
//		return executeDelete(sqlBuilder.deleteStatement());
//	}
	
	internal SqlDataAdapter getInternalDataAdapter() {
		return internalDataAdapter;
	}
}

}