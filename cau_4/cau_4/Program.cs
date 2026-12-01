using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace cau_3
{
    class Character
    {
        private int _id;
        private int _hp = 100;
        private string _name;
        private int _damage;
        public int Hp
        {
            get { return _hp; }
        }
        public int Id { get { return _id; } }
        public string Name { get { return _name; } }
        public int Damage { get { return _damage; } }
        public Character(int id, string name, int hp, int damage)
        {
            _id = id;
            _hp = hp;
            _name = name;
            _damage = damage;
        }
        public Character()
        {
            _id = 0;
            _hp = 100;
            _name = "Unknown";
            _damage = 10;

        }
        public virtual string GetInfor()
        {
            return $"ID :{_id} | Name :{_name} | HP :{_hp} | Damage :{_damage} ";
        }
    }
    internal class Program
    {
        static void Main()
        {
            Character a = new Character(1, "Kninght", 100, 40);
            Console.WriteLine(a.GetInfor());
            Character b = new Character(2, "Goblin", 50, 100);
            Console.WriteLine(b.GetInfor());
            
        }
    }
}
