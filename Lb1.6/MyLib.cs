using System.Collections.Generic;

namespace MyLib
{
   
    public interface IDigits
    {
        string GetDigits();
    }

    
    public class MyLine : IDigits
    {
        private string txt; // Прихована змінна

        public MyLine(string t)
        {
            txt = t;
        }

       
        public string Txt
        {
            get { return txt; }
        }

        
        public string GetDigits()
        {
            string res = ""; 
            foreach (char c in txt) 
            {
                if (char.IsDigit(c)) 
                {
                    res = res + c; 
                }
            }
            return res;
        }
    }

    
    public class MyDoc : IDigits
    {
        
        private List<MyLine> lines = new List<MyLine>();

        
        public List<MyLine> Lines
        {
            get { return lines; }
        }

        public void Add(MyLine line)
        {
            lines.Add(line);
        }

        public void Remove(string target)
        {
            
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].Txt == target) 
                {
                    lines.RemoveAt(i); 
                    break; // Зупиняємо цикл
                }
            }
        }

        public void Replace(string oldTxt, MyLine newLine)
        {
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].Txt == oldTxt)
                {
                    lines[i] = newLine; 
                    break;
                }
            }
        }

        public void Clear()
        {
            lines.Clear();
        }

        public int Count()
        {
            return lines.Count;
        }

        
        public string GetDigits()
        {
            string res = "";
            foreach (MyLine line in lines)
            {
                res = res + line.GetDigits(); 
            }
            return res;
        }
    }
}