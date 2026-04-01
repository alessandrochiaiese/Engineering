using System;

namespace Mathematic.Matricial
{
    class MatrixRandom
    {
        public int[][] _weight_rel { get; set; }
        public int _order { get; set; }
        private int _squareorder { get; set; }
        private int _numbertriangle { get; set; }
        public int[] _elementtriangle { get; set; }
        MatrixRandom()
        {
            _order = new int();
            _squareorder = new int();
            _numbertriangle = new int();
        }
        MatrixRandom(int _order)
        {
            this._order = _order;
            _weight_rel = new int[this._order][];
            _squareorder = this._order ^ 2;
            _numbertriangle = (_squareorder - this._order) / 2;
            _elementtriangle = new int[_numbertriangle];
            SetTriangleRandom();
        }
        void InitializeMatrix()
        {
            for (int i = 0; i <= this._order; i++)
                for (int j = 0; j <= this._order; j++)
                    if (i == j) _weight_rel[i][j] = 1;
                    else _weight_rel[i][j] = 0;
        }
        void SetTriangleRandom()
        {
            int[] _elementtriangle = new int[_numbertriangle];
            Random rnd = new Random();
            for (int i = 0; i <= _numbertriangle; i++)
                _elementtriangle[i] = (int)rnd.NextDouble() - 9;
            this._elementtriangle = _elementtriangle;
        }

        // j\i 0  1   2   3   4
        //  0  1 [0] [1] [2] [3]
        //  1     1  [4] [5] [6]
        //  2         1  [7] [8]
        //  3             1  [9]
        //  4                 1
        void PrepareMatrix()
        {
            int k = 0;
            for (int i = 0; i <= this._order; i++)
                for (int j = 0; j <= this._order; j++)
                {
                    if (j <= i) _weight_rel[i][j] = _elementtriangle[k];
                    else if (j == i) _weight_rel[i][j] = 1;
                    else _weight_rel[i][j] = 1 / _elementtriangle[k];
                    k++;
                }
        }
    }
    /// <summary>
    /// Random Matrix to test Constincy of Matrix.
    /// Created for Analytical Hierarchical Processing
    /// </summary>
    class RandomMatrix
    {
        public int[][] _weight_rel { get; set; }
        public int _order { get; set; }
        private int _squareorder { get; set; }
        private int _numbertriangle { get; set; }
        public int[] _elementtriangle { get; set; }
        RandomMatrix()
        {
            _order = new int();
            _squareorder = new int();
            _numbertriangle = new int();
        }
        RandomMatrix(int _order)
        {
            this._order = _order;
            _weight_rel = new int[this._order][];
            _squareorder = this._order ^ 2;
            _numbertriangle = (_squareorder - this._order) / 2;
            _elementtriangle = new int[_numbertriangle];
            SetTriangleRandom();
        }
        void InitializeMatrix()
        {
            for (int i = 0; i <= this._order; i++)
                for (int j = 0; j <= this._order; j++)
                    if (i == j) _weight_rel[i][j] = 1;
                    else _weight_rel[i][j] = 0;
        }
        void SetTriangleRandom()
        {
            int[] _elementtriangle = new int[_numbertriangle];
            Random rnd = new Random();
            for (int i = 0; i <= _numbertriangle; i++)
                _elementtriangle[i] = (int)rnd.NextDouble() - 9;
            this._elementtriangle = _elementtriangle;
        }

        // j\i 0  1   2   3   4
        //  0  1 [0] [1] [2] [3]
        //  1     1  [4] [5] [6]
        //  2         1  [7] [8]
        //  3             1  [9]
        //  4                 1
        void PrepareMatrix()
        {
            int k = 0;
            for (int i = 0; i <= this._order; i++)
                for (int j = 0; j <= this._order; j++)
                {
                    if (j <= i) _weight_rel[i][j] = _elementtriangle[k];
                    else if (j == i) _weight_rel[i][j] = 1;
                    else _weight_rel[i][j] = 1 / _elementtriangle[k];
                    k++;
                }
        }
    }

}
