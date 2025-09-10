using System;

namespace TvConsoleApp
{
    
    public interface IRemoteControl
    {
        void PowerOn();
        void PowerOff();
        void ChangeChannel(int channel);
    }

  
    public abstract class Tv : IRemoteControl
    {
        public string Brand { get; set; }
        public bool IsOn { get; private set; }

        public void PowerOn()
        {
            IsOn = true;
            Console.WriteLine($"{Brand} is turned ON.");
        }

        public void PowerOff()
        {
            IsOn = false;
            Console.WriteLine($"{Brand} is turned OFF.");
        }

        public abstract void ChangeChannel(int channel);
    }

    
    public class DigitalTv : Tv
    {
        public override void ChangeChannel(int channel)
        {
            if (IsOn)
                Console.WriteLine($"Digital channel set to {channel}.");
            else
                Console.WriteLine("Please turn ON the TV first.");
        }
    }

    
    public class AnalogTv : Tv
    {
        public override void ChangeChannel(int channel)
        {
            if (IsOn)
                Console.WriteLine($"Analog channel set to {channel}.");
            else
                Console.WriteLine("Please turn ON the TV first.");
        }
    }

    
    public class User
    {
        private readonly IRemoteControl _remote;

        public User(IRemoteControl remote)
        {
            _remote = remote;
        }

        public void UseTv()
        {
            _remote.PowerOn();
            _remote.ChangeChannel(3);
            _remote.PowerOff();
        }
    }

   
    class Program
    {
        static void Main(string[] args)
        {
            IRemoteControl digital = new DigitalTv { Brand = "Samsung" };
            IRemoteControl analog = new AnalogTv { Brand = "Sony" };

            User user1 = new User(digital);
            user1.UseTv();

            Console.WriteLine("--------------");

            User user2 = new User(analog);
            user2.UseTv();

            Console.ReadKey();
        }
    }
}