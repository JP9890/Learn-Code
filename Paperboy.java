public class Paperboy {
    public void collectPayment(Customer customer, double paymentAmount) {
        boolean paymentSuccessful = customer.pay(paymentAmount);
        
        if (!paymentSuccessful) {
            // come back later
        }
    }
}