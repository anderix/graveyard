//using com.datajets;
using com.datajets.sql;
using System.Data.OleDb;
using System.Data;
using System;

namespace com.datajets.sql.oledb {

internal class OleDbStatement : Statement {
	internal System.Data.OleDb.OleDbDataAdapter internalDataAdapter = null;
	internal OleDbConnection con = null;
	private string sql;
//	private SqlBuilder sqlBuilder;

	internal OleDbStatement(OleDbConnection con) {
		this.con = con;
	}

	internal OleDbStatement(OleDbConnection con, string sql) {
		this.con = con;
		this.sql = sql;
	}

//	internal OleDbStatement(OleDbConnection con, SqlBuilder sqlBuilder) {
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
			OleDbCommand cmd;
			if ( con.getAutoCommit() ) {
				cmd = new OleDbCommand(sql, con.getInternalConnection());
			} else {
				cmd = new OleDbCommand(sql, con.getInternalConnection(), con.getInternalTransaction());
			}
			internalDataAdapter = new OleDbDataAdapter(cmd);
			OleDbResultSet resultSet = new OleDbResultSet(this);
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
			OleDbCommand cmd;
			if ( con.getAutoCommit() ) {
				cmd = new OleDbCommand(sql, con.getInternalConnection());
			} else {
				cmd = new OleDbCommand(sql, con.getInternalConnection(), con.getInternalTransaction());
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
			OleDbCommand cmd;
			if ( con.getAutoCommit() ) {
				cmd = new OleDbCommand(sql, con.getInternalConnection());
			} else {
				cmd = new OleDbCommand(sql, con.getInternalConnection(), con.getInternalTransaction());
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
	
	internal OleDbDataAdapter getInternalDataAdapter() {
		return internalDataAdapter;
	}
}

}