namespace com.datajets.sql {

public interface CallableStatement : PreparedStatement {
	bool getBoolean(int parameterIndex);
	byte getByte(int parameterIndex);
	double getDouble(int parameterIndex);
	float getFloat(int parameterIndex);
	int getInt(int parameterIndex);
	long getLong(int parameterIndex);
	short getShort(int parameterIndex);
	string getString(int parameterIndex);
	void registerOutParameter(int parameterIndex, int sqlType);//change to enum
}

}

