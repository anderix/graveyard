namespace com.datajets.sql {

public interface ResultSet {
	void close();
	bool getBoolean(int columnIndex);
	bool getBoolean(string columnName);
	byte getByte(int columnIndex);
	byte getByte(string columnName);
	double getDouble(int columnIndex);
	double getDouble(string columnName);
	float getFloat(int columnIndex);
	float getFloat(string columnName);
	int getInt(int columnIndex);
	int getInt(string columnName);
	long getLong(int columnIndex);
	long getLong(string columnName);
	short getShort(int columnIndex);
	short getShort(string columnName);
	string getString(int columnIndex);
	string getString(string columnName);
	object getObject(int columnIndex);
	object getObject(string columnName);
	bool next();
}

}
