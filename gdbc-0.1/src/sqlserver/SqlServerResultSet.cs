using com.datajets.sql;
using System.Data.SqlClient;
using System.Data;
using System;

namespace com.datajets.sql.sqlserver {

internal class SqlServerResultSet : ResultSet {
	SqlServerStatement stmt = null;
	DataSet dataSet = null;
	DataTable dataTable = null;
	int currentRow = -1;

	internal SqlServerResultSet(SqlServerStatement stmt) {
		try {
			this.stmt = stmt;
			SqlDataAdapter dataAdapter = stmt.getInternalDataAdapter();
			dataSet = new DataSet();
			dataAdapter.Fill(dataSet);
			dataTable = dataSet.Tables[0];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public void close() {
		dataSet = null;
		dataTable = null;
		currentRow = -1;
}

	public bool getBoolean(int columnIndex) {
		try {
			return (bool)dataTable.Rows[currentRow][columnIndex];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public bool getBoolean(string columnName) {
		try {
			return (bool)dataTable.Rows[currentRow][columnName];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public byte getByte(int columnIndex) {
		try {
			return (byte)dataTable.Rows[currentRow][columnIndex];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public byte getByte(string columnName) {
		try {
			return (byte)dataTable.Rows[currentRow][columnName];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public double getDouble(int columnIndex) {
		try {
			return (double)dataTable.Rows[currentRow][columnIndex];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public double getDouble(string columnName) {
		try {
			return (double)dataTable.Rows[currentRow][columnName];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public float getFloat(int columnIndex) {
		try {
			return (float)dataTable.Rows[currentRow][columnIndex];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public float getFloat(string columnName) {
		try {
			return (float)dataTable.Rows[currentRow][columnName];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public int getInt(int columnIndex) {
		try {
			return (int)dataTable.Rows[currentRow][columnIndex];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public int getInt(string columnName) {
		try {
			return (int)dataTable.Rows[currentRow][columnName];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public long getLong(int columnIndex) {
		try {
			return (long)dataTable.Rows[currentRow][columnIndex];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public long getLong(string columnName) {
		try {
			return (long)dataTable.Rows[currentRow][columnName];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public short getShort(int columnIndex) {
		try {
			return (short)dataTable.Rows[currentRow][columnIndex];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}
	
	public short getShort(string columnName) {
		try {
			return (short)dataTable.Rows[currentRow][columnName];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public string getString(int columnIndex) {
		try {
			return (string)dataTable.Rows[currentRow][columnIndex];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public string getString(string columnName) {
		try {
			return (string)dataTable.Rows[currentRow][columnName];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public object getObject(int columnIndex) {
		try {
			return (object)dataTable.Rows[currentRow][columnIndex];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public object getObject(string columnName) {
		try {
			return (object)dataTable.Rows[currentRow][columnName];
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

	public bool next() {
		try {
			if (dataTable.Rows.Count-1 >= ++currentRow) {
				return true;
			} else {
				return false;
			}
		} catch(Exception ex) {
			throw new SQLException(ex.Message);
		}
	}

}

}