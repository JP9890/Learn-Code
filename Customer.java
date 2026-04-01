public class Customer {
    private String firstName;
    private String lastName;
    private Wallet myWallet;

    public String getFirstName() { return firstName; }
    public String getLastName() { return lastName; }
    
    public boolean pay(double amount) {
        if (myWallet != null && myWallet.getTotalMoney() >= amount) {
            myWallet.subtractMoney((float) amount);
            return true;
        }
        return false;
    }
}