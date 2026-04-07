namespace com.datajets.sql {

public interface Driver {

	Connection connect(string url, string username, string password);
	Connection connect(string url);
}

}
