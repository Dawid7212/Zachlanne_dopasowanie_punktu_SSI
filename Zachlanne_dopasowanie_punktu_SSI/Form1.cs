namespace Zachlanne_dopasowanie_punktu_SSI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int[,] znaki_wz_1 = new int[,]
        {
            { 0, 0, 0, 1 },
            { 0, 0, 1, 1 },
            { 0, 1, 0, 1 },
            { 0, 0, 0, 1 },
            { 0, 0, 0, 1 }
        };

        int[,] znaki_wz_2 = new int[,]
        {
            { 0, 1, 1, 1 },
            { 1, 0, 0, 1 },
            { 0, 0, 1, 0 },
            { 0, 1, 0, 0 },
            { 1, 1, 1, 1 }
        };
        int[,] znaki_wz_3 = new int[,]
        {
            { 1, 1, 1, 0 },
            { 0, 0, 0, 1 },
            { 1, 1, 1, 1 },
            { 0, 0, 0, 1 },
            { 1, 1, 1, 0 }
        };
        int[,] znaki_tst_1 = new int[,]
        {
            { 0, 0, 0, 0 },
            { 0, 0, 1, 1 },
            { 0, 1, 1, 1 },
            { 0, 0, 0, 1 },
            { 0, 0, 0, 1 }
        };
        int[,] znaki_tst_2 = new int[,]
        {
            { 1, 1, 1, 1 },
            { 0, 0, 0, 1 },
            { 1, 1, 1, 1 },
            { 0, 0, 1, 1 },
            { 1, 1, 1, 1 }
        };
        int[,] znaki_tst_3 = new int[,]
        {
            { 1, 1, 1, 1 },
            { 0, 0, 0, 1 },
            { 0, 0, 1, 0 },
            { 1, 1, 0, 0 },
            { 1, 1, 1, 1 }
        };
        private void Form1_Load(object sender, EventArgs e)
        {
            int[][,] znaki_wzorcowe = {znaki_wz_1, znaki_wz_2, znaki_wz_3};
            int[][,] znaki_testowe = { znaki_tst_1, znaki_tst_2, znaki_tst_3 };
            int wybrana = 1;
            wybrana -= 1;
            int x = ZnajdzNajpodobniejszaBitmape(znaki_wzorcowe, znaki_testowe[wybrana]);
            RTB1.AppendText("Wybrano bitmapę testową nr: "+(wybrana+1)+"\n");
            RTB1.AppendText("Najbardziej zbliżona to bitmapa wzorcowa nr: " + (x+1));
        }
        public int ZnajdzNajpodobniejszaBitmape(int[][,] bitmapyWzorcowe, int[,] bitmapaRozpatrywana)
        {
            int najbliższa = 0;
            List<double> lista = new List<double>();
            for (int i = 0; i < bitmapyWzorcowe.Length; i++)
            {
                lista.Add(-1 * (miara_niepodobienstwa(bitmapyWzorcowe[i], bitmapaRozpatrywana) + miara_niepodobienstwa(bitmapaRozpatrywana, bitmapyWzorcowe[i])));
            }
            najbliższa = lista.IndexOf(lista.Max());
            return najbliższa;
        }
        public double miara_niepodobienstwa(int[,] BA, int[,]BB)
        {
            double miara = 0.0;
            for (int i=0; i<BA.GetLength(0); i++) {   //i = wiersze w BA
                for (int j = 0; j < BA.GetLength(1); j++)  //j - kolumny w BA
                {
                    if (BA[i,j]==1)
                    {
                        double odl_min = double.PositiveInfinity;
                        for (int k = 0; k < BB.GetLength(0); k++) //k - wiersze w BB
                        {
                            for (int l = 0; l < BB.GetLength(1); l++) //l - kolumny w  BB
                            {
                                if (BB[k, l] == 1)
                                {
                                    double odl_akt = Manhattan(i, j , k, l);
                                    //double odl_akt = Euklides(i, j, k, l);
                                    odl_min = Math.Min(odl_min, odl_akt);
                                }
                            }
                        }
                        miara += odl_min;
                    }
                }
            }
            return miara;
        }

        public double Euklides(int ax, int ay, int bx, int by)
        {
            return (Math.Sqrt(Math.Pow(ax - bx, 2) + Math.Pow(ay - by, 2)));
        }
        public double Manhattan(int ax, int ay, int bx, int by)
        {
            return (Math.Abs(ax - bx) + Math.Abs(ay - by));
        }
    }
}
