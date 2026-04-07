namespace com.datajets.sql {

public class DriverNotFoundException: System.ApplicationException {
	public DriverNotFoundException(): base("The driver specified was not found in the system.") {
	}
}

}
