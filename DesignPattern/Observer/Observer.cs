using System;

namespace DesignPattern.Observer
{
    public class ConcreteObserver : IObserver
    {
        //1) allow to hold the observers name
        public string UserName { get; private set; }

        //2) creating the observer (constructor)
        public ConcreteObserver(string userName)
        {
            this.UserName = userName;
            Console.WriteLine($"New User Created: {this.UserName}");
        }

        //3) registering the observer with the subject
        public void AddSubscriber(ISubject subject)
        {
            subject.RegisterObserver(this);
        }

        //4) removing the observer from the subject
        public void RemoveSubscriber(ISubject subject)
        {
            subject.RemoveObserver(this);
        }

        //5) observer will get a notification from the subject using the following method
        public void Update(string availability)
        {
            Console.WriteLine($"Hello {this.UserName}, Product is now {availability}.");
            Console.WriteLine("Message sent to: " + this.UserName);
        }
    }
}