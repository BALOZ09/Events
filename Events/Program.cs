using Events;


    BankingSystem bank = new BankingSystem(100); 
    KeyListener listener = new KeyListener();


    listener.OnBalanceCheck += (s, e) => bank.ShowBalance();
    listener.OnWithdraw += (s, e) => bank.WithdrawMoney();
    listener.OnAddMoney += (s, e) => bank.AddMoney();


    listener.StartListening();
