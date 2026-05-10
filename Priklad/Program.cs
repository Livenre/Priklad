using System;
using System.Text;

namespace FSM_Demo
{
    // 1. Інтерфейс стану
    public interface IState
    {
        void Enter();
        void Update();
        void Exit();
    }

    // 2. Контекст
    public class SmartBot
    {

        private IState _currentState;
        public bool SeesPlayer { get; set; } = false;

        public void SetState(IState newState)
        {
            _currentState?.Exit();
            Console.WriteLine("-------------------------------------------------");
            _currentState = newState;
            _currentState.Enter();
        }

        public void Update()
        {
            _currentState?.Update();
        }
    }

    // 3. Стан 1: Очікування
    public class IdleState : IState
    {
        private SmartBot _bot;
        public IdleState(SmartBot bot) => _bot = bot;

        public void Enter() => Console.WriteLine("[СТАН: IDLE] Бот зупинився. Анімація: дихає.");

        public void Update()
        {
            Console.WriteLine("Бот: Патрулюю територію... гравця не видно.");
            if (_bot.SeesPlayer)
            {
                Console.WriteLine("->->-> ПОДІЯ: Бот помітив гравця! <-<-<-");
                _bot.SetState(new AttackState(_bot));
            }
        }

        public void Exit() => Console.WriteLine("[ВИХІД] Бот виходить з режиму очікування.");
    }

    // 4. Стан 2: Атака
    public class AttackState : IState
    {
        private SmartBot _bot;
        public AttackState(SmartBot bot) => _bot = bot;

        public void Enter() => Console.WriteLine("[СТАН: ATTACK] Бот дістає зброю! Анімація: прицілювання.");

        public void Update()
        {
            Console.WriteLine("Бот: Стріляю в гравця! Піу-піу!");
            if (!_bot.SeesPlayer)
            {
                Console.WriteLine("->->-> ПОДІЯ: Гравець сховався! <-<-<-");
                _bot.SetState(new IdleState(_bot));
            }
        }

        public void Exit() => Console.WriteLine("[ВИХІД] Бот ховає зброю.");
    }

    // 5. Симуляція гри
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("-_-_- Симуляція FSM (Скінченний Автомат) -_-_-");
            SmartBot bot = new SmartBot();

            bot.SetState(new IdleState(bot));

            while (true)
            {
                Console.WriteLine("\n[Натисніть ENTER для наступного кадру | Натисніть 'P' щоб показати/сховати гравця | 'Q' для виходу]");
                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.Q) break;

                if (key == ConsoleKey.P)
                {
                    bot.SeesPlayer = !bot.SeesPlayer;
                }

                bot.Update();
            }
        }
    }
}