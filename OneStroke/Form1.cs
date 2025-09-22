namespace OneStroke
{
    public partial class Form1 : Form
    {
        private const int width = 20; // 横のセル数

        private const int height = 20; // 縦のセル数

        private const int size = 32; // 1セルあたりのサイズ(縦・横のピクセル数)

        private int[,] cells = new int[width, height]; // セル

        private int mx = width / 2; // 自機のX座標

        private int my = height / 2; // 自機のY座標


        public Form1() // コンストラクタ
        {
            InitializeComponent();

            Init();

            Refresh();
        }

        //private void Init() // セル初期化
        //{
        //    // 0で埋め尽くす
        //    for (int x = 0; x < width; x++)
        //    {
        //        for (int y = 0; y < height; y++)
        //        {
        //            cells[x, y] = 0;
        //        }
        //    }

        //    cells[mx, my] = 1; // 最初に自機がいる箇所に軌跡を置く
        //}

        //private void Init() // セル初期化
        //{
        //    // 2で埋め尽くす
        //    for (int x = 0; x < width; x++)
        //    {
        //        for (int y = 0; y < height; y++)
        //        {
        //            cells[x, y] = 2;
        //        }
        //    }

        //    // 中央あたりに四角く空間を空ける
        //    for (int x = 5; x < 15; x++)
        //    {
        //        for (int y = 5; y < 15; y++)
        //        {
        //            cells[x, y] = 0;
        //        }
        //    }

        //    // 最初に自機がいる箇所に軌跡を置く
        //    cells[mx, my] = 1;
        //}

        private int stage = 0; // ステージ番号

        private void Init0() // セル初期化(マップデータ使用時)
        {
            // マップデータ
            for (int y = 0; y < Map.Stages[stage].Length; y++)
            {
                for (int x = 0; x < Map.Stages[stage][y].Length; x++)
                {
                    var s = Map.Stages[stage][y].Substring(x, 1);
                    if (s == "M")
                    {
                        mx = x;
                        my = y;
                    }
                    else
                    {
                        cells[x, y] = int.Parse(s);
                    }
                }
            }


            // 最初に自機がいる箇所に軌跡を置く
            cells[mx, my] = 1;
        }

        //private void Form1_Paint(object sender, PaintEventArgs e) // 描画メソッド
        //{
        //    for (int x = 0; x < width; x++)
        //    {
        //        for (int y = 0; y < height; y++)
        //        {
        //            if (mx == x && my == y) // 自機の座標だったらピンク色の四角を描く
        //            {
        //                e.Graphics.FillRectangle(Brushes.Salmon, mx * size, my * size, size, size);
        //            }
        //            else if (cells[x, y] == 0) // 何もないセルだったら青い四角(塗りつぶしなし)を描く
        //            {
        //                e.Graphics.DrawRectangle(Pens.DeepSkyBlue, x * size, y * size, size, size);
        //            }
        //            else if (cells[x, y] == 1) // 軌跡のセルだったら青い四角(塗りつぶし)を描く
        //            {
        //                e.Graphics.FillRectangle(Brushes.DeepSkyBlue, x * size, y * size, size, size);
        //            }
        //        }
        //    }
        //}

        private void Form1_Paint(object sender, PaintEventArgs e) // 描画メソッド
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (mx == x && my == y) // 自機の座標だったらピンク色の四角を描く
                    {
                        e.Graphics.FillRectangle(Brushes.Salmon, mx * size, my * size, size, size);
                    }
                    else if (cells[x, y] == 0) // 何もないセルだったら青い四角(塗りつぶしなし)を描く
                    {
                        e.Graphics.DrawRectangle(Pens.DeepSkyBlue, x * size, y * size, size, size);
                    }
                    else if (cells[x, y] == 1) // 軌跡のセルだったら青い四角(塗りつぶし)を描く
                    {
                        e.Graphics.FillRectangle(Brushes.DeepSkyBlue, x * size, y * size, size, size);
                    }
                    else if (cells[x, y] == 2) // 壁のセルだったら濃い青い四角(塗りつぶし)を描く(追加)
                    {
                        e.Graphics.FillRectangle(Brushes.CornflowerBlue, x * size, y * size, size, size);
                        e.Graphics.DrawRectangle(Pens.Black, x * size, y * size, size, size);
                    }
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e) // キー押下時処理
        {
            try
            {
                bool move = false; // 動きがあったか
                int mx0 = mx; // 現在の自機のX座標を保持
                int my0 = my; // 現在の自機のY座標を保持

                switch (e.KeyCode)
                {
                    case Keys.Up: // ↑押下時
                        my--;
                        if (my == -1 || cells[mx, my] != 0) my = my0;
                        else move = true;
                        break;
                    case Keys.Down: // ↓押下時
                        my++;
                        if (my == height || cells[mx, my] != 0) my = my0;
                        else move = true;
                        break;
                    case Keys.Left: // ←押下時
                        mx--;
                        if (mx == -1 || cells[mx, my] != 0) mx = mx0;
                        else move = true;
                        break;
                    case Keys.Right: // →押下時
                        mx++;
                        if (mx == width || cells[mx, my] != 0) mx = mx0;
                        else move = true;
                        break;
                }

                if (move)
                {
                    cells[mx, my] = 1; // 軌跡を置く
                    Refresh(); // 画面再描画
                    e.Handled = true; // キー押下時の他の処理が動作しないようにする(なくても問題なさそうだけど一応)
                    if (IsOver()) // 判定とおめでとうメッセージの追加
                    {
                        MessageBox.Show("おめでとう!");
                        stage++;
                        if (stage >= Map.Stages.Length)
                        {
                            stage = 0;
                        }
                        Init();
                        Refresh();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private bool IsOver() // クリアしたか判定する
        {
            bool result = true;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (cells[x, y] == 0) // 何もないセルが存在したら
                    {
                        result = false; // まだ終わっていないものとする
                        break;
                    }
                }
            }

            return result;
        }

        // ============================================================

        private int vx = 0; // X方向移動増分

        private int vy = 0; // Y方向移動増分

        private int length = 0; // 移動する長さ

        private Random random = new Random(); // 乱数発生オブジェクト

        private void Init() // 初期化3
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    cells[x, y] = 2;
                }
            }

            cells[mx, my] = 0;

            timProgress.Start();
        }

        private void timProgress_Tick(object sender, EventArgs e) // タイマーTICK時処理
        {
            if (vx == 0 && vy == 0)
            {
                if (plusOneOrMinusOne() == -1)
                {
                    vx = plusOneOrMinusOne();
                }
                else
                {
                    vy = plusOneOrMinusOne();
                }
                length = random.Next(10) + 5;
            }

            MoveCell();
        }

        private int plusOneOrMinusOne() // 1または-1をランダムに返すメソッド
        {
            return random.Next(2) * 2 - 1;
        }

        private void MoveCell() // 1マス移動する
        {
            int mx0 = mx;
            int my0 = my;

            mx += vx;
            my += vy;

            if (mx == -1 || my == -1 || mx == width || my == height || cells[mx, my] != 2)
            {
                mx = mx0;
                my = my0;
                if (IsEnded())
                {
                    timProgress.Stop();
                    //MessageBox.Show(this, "おわり"); // コメントアウト
                    StartGame(); // 追加
                }
                else
                {
                    Turn();
                }
            }
            else
            {
                cells[mx, my] = 0;
                length--;
                if (length == 0) Turn();
            }

            Refresh();
        }

        private bool IsEnded() // 終了したか判定する(4方が全て0になっていないか確認する) 
        {
            return (mx - 1 < 0 || cells[mx - 1, my] == 0) && (mx + 1 >= width || cells[mx + 1, my] == 0)
                && (my - 1 < 0 || cells[mx, my - 1] == 0) && (my + 1 >= height || cells[mx, my + 1] == 0);
        }

        private void Turn() // 方向転換する
        {
            if (vx != 0) // 横移動中だったら
            {
                vx = 0;
                vy = plusOneOrMinusOne();
            }
            else // 縦移動中だったら
            {
                vx = plusOneOrMinusOne();
                vy = 0;
            }
            length = random.Next(10) + 5;
        }

        private void Form1_Click(object sender, EventArgs e)
        {
            Init();
            timProgress.Start(); // 撮影用
        }

        // --------------------------------------------------

        private void StartGame() // 自動でステージ作成後、ゲームを開始する処理
        {
            cells[mx, my] = 1;

            Refresh();

            MessageBox.Show(this, "ゲーム開始");
        }
    }
}