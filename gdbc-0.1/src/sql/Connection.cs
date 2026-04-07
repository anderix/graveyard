//using com.datajets;

namespace com.datajets.sql {

public interface Connection {
	void close();
	Statement createStatement();
	Statement createStatement(string sql);
//	Statement createStatement(SqlBuilder sqlBuilder);
	void commit();
	void rollback();
	void setAutoCommit(bool autoCommit);
	bool getAutoCommit();
//	PreparedStatement prepareStatement(string parameterizedSql);
//	CallableStatement prepareCall(string parameterizedSql);
}

}
