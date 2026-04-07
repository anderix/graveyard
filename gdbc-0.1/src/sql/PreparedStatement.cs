namespace com.datajets.sql {

public interface PreparedStatement : Statement {
	new ResultSet executeQuery();
	new int executeUpdate();
	new int executeInsert();
	void setBoolean(int parameterIndex, bool newval);
	void setByte(int parameterIndex, byte newval);
	void setDouble(int parameterIndex, double newval);
	void setFloat(int parameterIndex, float newval);
	void setInt(int parameterIndex, int newval);
	void setLong(int parameterIndex, long newval);
	void setShort(int parameterIndex, short newval);
	void setString(int parameterIndex, string newval);
}

}

