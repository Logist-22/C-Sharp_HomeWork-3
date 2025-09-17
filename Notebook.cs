using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_3
{
    internal class Notebook
    {
        private string[] notes;
        private int count;
        public Notebook()
        {
            notes = new string[5];
            count = 0;
        }
        public Notebook(int numberNote)
        {
            if (count < 0)
            { 
                Console.WriteLine("Ошибка ввода данных (количесвто не может быть отрицательным)");
                notes = null; 
                return;
            }
            else
            {
                notes = new string[numberNote];
                count =0;                                      
            }
        }
        public void AddNote(string note) 
        {
            if (note == null)
            {
                Console.WriteLine("Ошибка ввода данных (количесвто не может быть отрицательным)");
            }
            if (count == notes.Length)
            {
                Array.Resize(ref notes, notes.Length * 2);                
            }
            notes[count] = note;
            count++;
        }
        public string this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                    throw new IndexOutOfRangeException("Индекс находится вне диапазона заметок");
                return notes[index];
            }
            set
            {
                if (index < 0 || index >= count)
                    throw new IndexOutOfRangeException("Индекс находится вне диапазона заметок");
                notes[index] = value;
            }
        }
        public string[] GetAllNotes()
        {
            string[] allNotes = new string[count];
            Array.Copy(notes, allNotes, count);
            return allNotes;
        }
    }
}
