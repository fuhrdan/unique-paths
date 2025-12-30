//*****************************************************************************
//** 62. Unique Paths                                               leetcode **
//*****************************************************************************
//** A grid of hope from start to end,                                       **
//** Two choices down each step we send.                                     **
//** We count each path, cache what we see,                                  **
//** Then halve the sum and one truth made free.                             **
//*****************************************************************************

long long fun(int m, int n, int i, int j, long long** arr)
{
    long long x;

    if ((i == m && j == n - 1) || (i == m - 1 && j == n))
    {
        return 1;
    }

    if (i < 0 || j < 0 || i >= m || j >= n)
    {
        return 0;
    }

    if (arr[i][j] != 0)
    {
        return arr[i][j];
    }

    x = fun(m, n, i, j + 1, arr) +
        fun(m, n, i + 1, j, arr);

    arr[i][j] = x;
    return x;
}

int uniquePaths(int m, int n)
{
    long long** arr;
    long long count;
    int i;
    int retval;

    arr = (long long**)malloc(sizeof(long long*) * m);
    for (i = 0; i < m; i++)
    {
        arr[i] = (long long*)calloc(n, sizeof(long long));
    }

    count = fun(m, n, 0, 0, arr);

    retval = (int)(count / 2);

    for (i = 0; i < m; i++)
    {
        free(arr[i]);
    }
    free(arr);

    return retval;
}