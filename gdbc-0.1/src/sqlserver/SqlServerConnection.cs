//using com.datajets;
using com.datajets.sql;
using System.Data.SqlClient;
using System;

namespace com.datajets.sql.sqlserver {

internal class SqlServerConnection : Connection {
	private SqlConnection internalConnection = null;
	private SqlTransaction internalTransaction = null;
	private bool autoCommit = true;

	internal SqlServerConnection(string conString) {
		try {
			internalConnection = new SqlConnection(conString); 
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
			return new SqlServerStatement(this);
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public Statement createStatement(string sql) {
		try {
			return new SqlServerStatement(this, sql);
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

//	public Statement createStatement(SqlBuilder sqlBuilder) {
//		try {
//			return new SqlServerStatement(this, sqlBuilder);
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

	internal SqlConnection getInternalConnection() {
			return internalConnection;
	}

	internal SqlTransaction getInternalTransaction() {
			return internalTransaction;
	}
	

/*
	public PreparedStatement prepareStatement(string parameterizedSql) {
		try {
			return new SqlServerPreparedStatement(parameterizedSql, this);
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}
*/	
/*
	public CallableStatement prepareCall(string parameterizedSql) {
		try {
			return new SqlServerCallableStatement(parameterizedSql, this);
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}	
	}
*/
}

}
