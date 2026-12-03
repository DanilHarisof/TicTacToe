using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace AutoKresticNolik
{
    internal class TicTacToe
    {
        public bool win { get; private set; }
        public bool gameOver { get; private set; } = false;
        public int FieldSize { get; init; }
        public Type[,] FieldStatus;
        public Type hod { get; set; } = Type.Krestik;

        public TicTacToe(int fieldSize)
        {
            this.FieldSize = fieldSize;
            this.FieldStatus = new Type[fieldSize, fieldSize];
        }

        public bool IsEmpty(int position)
        {
            int x = position % FieldSize;
            int y = position / FieldSize;
            if (FieldStatus[y, x] == Type.None)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void Change(int position)
        {
            int x = position % FieldSize;
            int y = position / FieldSize;
            FieldStatus[y, x] = hod;
            if (Horisontal(hod) || Vertical(hod) || Diagonal(hod))
            {
                win = true;
                gameOver = true;
            }
            else
            {
                gameOver = true;
                foreach (var i in FieldStatus)
                {
                    if (i == Type.None)
                    {
                        gameOver = false;
                        break;
                    }
                }
            }
        }

        public bool Horisontal(Type hod)
        {
            for (int i = 0; i < FieldSize; i++)
            {
                win = true;
                for (int j = 0; j < FieldSize; j++)
                {
                    if (FieldStatus[i, j] != hod)
                    {
                        win = false;
                        break;
                    }
                }
                if (win == true)
                    return true;
            }
            return false;
        }

        public bool Vertical(Type hod)
        {
            for (int i = 0; i < FieldSize; i++)
            {
                win = true;
                for (int j = 0; j < FieldSize; j++)
                {
                    if (FieldStatus[j, i] != hod)
                    {
                        win = false;
                        break;
                    }
                }
                if (win == true)
                    return true;
            }
            return false;
        }

        public bool Diagonal(Type hod)
        {
            win = true;
            for (int j = 0; j < FieldSize; j++)
            {
                if (FieldStatus[j, j] != hod)
                {
                    win = false;
                    break;
                }
            }
            if (win == true)
                return true;

            win = true;
            for (int i = 0; i < FieldSize; i++)
            {
                if (FieldStatus[i, FieldSize - i - 1] != hod)
                {
                    win = false;
                    break;
                }
            }
            return win;
        }
    }
}
