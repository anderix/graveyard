//using com.datajets.SqlBuilder;

namespace com.datajets.sql {

public interface Statement {
	void close();
	ResultSet executeQuery();
	ResultSet executeQuery(string sql);
//	ResultSet executeQuery(SqlBuilder sqlBuilder);
	int executeUpdate();
	int executeUpdate(string sql);
//	int executeUpdate(SqlBuilder sqlBuilder);
	int executeInsert();
	int executeInsert(string sql);
//	int executeInsert(SqlBuilder sqlBuilder);
	int executeDelete();
	int executeDelete(string sql);
//	int executeDelete(SqlBuilder sqlBuilder);
}

}

