using MVC_Визуално.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC_Визуално.Comtrollers
{
    public class AnimalControllers
    {
        List<Animal> ani = new List<Animal>();
        public string AddCat(string name,int age)
        {
            Cat c=new Cat(name,age);
            ani.Add(c);
            return $"The cat {name} was added";
        } public string AddDog(string name,int age)
        {
            Dog d=new Dog(name,age);
            ani.Add(d);
            return $"The dog {name} was added";
        }
        public List<string> PrintAllAni()
        {
            var l = ani.Select(x => x.ToString()).ToList();
            return l;
        }
        public List<string> MakethemSound()
        {
            var l=ani.Select(x => x.MakeSound()).ToList();
            return l;
        }
    }
}
