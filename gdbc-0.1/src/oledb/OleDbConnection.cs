//using com.datajets;
using com.datajets.sql;
using System.Data.OleDb;
using System;

namespace com.datajets.sql.oledb {

internal class OleDbConnection : Connection {
	private System.Data.OleDb.OleDbConnection internalConnection = null;
	private System.Data.OleDb.OleDbTransaction internalTransaction = null;
	private bool autoCommit = true;

	internal OleDbConnection(string conString) {
		try {
			internalConnection = new System.Data.OleDb.OleDbConnection(conString); 
			internalConnection.Open();
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public void close() {
		try {
			internalConnection.Close();
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}
	
	public Statement createStatement() {
		try {
			return new OleDbStatement(this);
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public Statement createStatement(string sql) {
		try {
			return new OleDbStatement(this, sql);
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

//	public Statement createStatement(SqlBuilder sqlBuilder) {
//		try {
//			return new OleDbStatement(this, sqlBuilder);
//		} catch(Exception ex) {
//			throw new SQLException(ex.Message);
//		}
//	}
	
	public void commit() {
		try {
			if ( !autoCommit ) {
				internalTransaction.Commit();
			}
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}
	
	public void rollback() {
		try {
			if ( !autoCommit ) {
				internalTransaction.Rollback();
			}
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}
	
	public bool getAutoCommit() {
		return autoCommit;
	}
	
	public void setAutoCommit(bool autoCommit) {
		try {
			if ( !autoCommit ) {
				internalTransaction = internalConnection.BeginTransaction();
			} else {
				if ( internalTransaction != null ) {
					internalTransaction.Rollback();
					internalTransaction = null;
				}
			}
			this.autoCommit = autoCommit;
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	internal System.Data.OleDb.OleDbConnection getInternalConnection() {
			return internalConnection;
	}

	internal System.Data.OleDb.OleDbTransaction getInternalTransaction() {
			return internalTransaction;
	}
	

/*
	public PreparedStatement prepareStatement(string parameterizedSql) {
		try {
			return new OleDbPreparedStatement(parameterizedSql, this);
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}
*/	
/*
	public CallableStatement prepareCall(string parameterizedSql) {
		try {
			return new OleDbCallableStatement(parameterizedSql, this);
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}	
	}
*/
}

}
