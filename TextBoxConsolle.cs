using System;
using System.Collections;
using System.Collections.Generic;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;

namespace Ive
{
    public abstract class ListBoxConsolle<T> : Grid
    {
        private Queue<T> db = new Queue<T>();                
        private int nl = 10;
        public int rowH = 20;

        public void WriteLine(T str)
        {
            db.Enqueue(str);            
        }

        

        public int MaxLines
        {
            get
            {
                return nl;
            }
            set
            {
                nl = value;
                RowDefinitions.Clear();
                for (int i = 0; i < nl; i++)
                {
                    RowDefinition rr = new RowDefinition();
                    rr.Height = new GridLength(rowH);
                    RowDefinitions.Add(rr);
                    TextBlock gg = new TextBlock();
                    Grid.SetRow(gg, i);                    
                    Children.Add(gg);
                }
            }
        }
        public abstract void ProcessLine(T dd, int RowIndex, TextBlock e);                

        public void UpdateData()
        {
            int i = 0;
            foreach (T ii in db)
            {                
                ProcessLine(ii, i,(TextBlock)Children[i]);
                i++;
                if (i == nl)
                {                    
                    break;
                }
            }

            if (db.Count > nl) db.Dequeue();
        }
    }


    public class ListBoxStringConsolle : ListBoxConsolle<string>
    {
        public override void ProcessLine(string dd, int i, TextBlock tt)
        {            
            tt.Text = dd;                     
        }
    }

}
