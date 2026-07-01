//*****************************************************************************
//** 2812. Find the Safest Path in a Grid                           leetcode **
//*****************************************************************************

typedef struct
{
    int r;
    int c;
    int safe;
} HeapNode;

static void heapSwap(HeapNode* a, HeapNode* b)
{
    HeapNode temp = *a;
    *a = *b;
    *b = temp;
}

static void heapPush(HeapNode* heap, int* heapSize, HeapNode node)
{
    int i = (*heapSize)++;

    heap[i] = node;

    while (i > 0)
    {
        int parent = (i - 1) / 2;

        if (heap[parent].safe >= heap[i].safe)
        {
            break;
        }

        heapSwap(&heap[parent], &heap[i]);
        i = parent;
    }
}

static HeapNode heapPop(HeapNode* heap, int* heapSize)
{
    HeapNode retVal = heap[0];

    heap[0] = heap[--(*heapSize)];

    int i = 0;

    while (1)
    {
        int left = (i * 2) + 1;
        int right = (i * 2) + 2;
        int largest = i;

        if (left < *heapSize && heap[left].safe > heap[largest].safe)
        {
            largest = left;
        }

        if (right < *heapSize && heap[right].safe > heap[largest].safe)
        {
            largest = right;
        }

        if (largest == i)
        {
            break;
        }

        heapSwap(&heap[i], &heap[largest]);
        i = largest;
    }

    return retVal;
}

int maximumSafenessFactor(int** grid, int gridSize, int* gridColSize)
{
    int n = gridSize;
    int total = n * n;
    int retVal = 0;

    int* dist = malloc(sizeof(int) * total);
    int* queue = malloc(sizeof(int) * total);
    bool* visited = calloc(total, sizeof(bool));

    int dirs[5] = {0, 1, 0, -1, 0};

    int head = 0;
    int tail = 0;

    for (int i = 0; i < total; i++)
    {
        dist[i] = -1;
    }

    for (int r = 0; r < n; r++)
    {
        for (int c = 0; c < n; c++)
        {
            if (grid[r][c] == 1)
            {
                int idx = (r * n) + c;

                dist[idx] = 0;
                queue[tail++] = idx;
            }
        }
    }

    while (head < tail)
    {
        int idx = queue[head++];
        int r = idx / n;
        int c = idx % n;

        for (int d = 0; d < 4; d++)
        {
            int nr = r + dirs[d];
            int nc = c + dirs[d + 1];

            if (nr >= 0 && nr < n && nc >= 0 && nc < n)
            {
                int nextIdx = (nr * n) + nc;

                if (dist[nextIdx] == -1)
                {
                    dist[nextIdx] = dist[idx] + 1;
                    queue[tail++] = nextIdx;
                }
            }
        }
    }

    HeapNode* heap = malloc(sizeof(HeapNode) * total);
    int heapSize = 0;

    heapPush(heap, &heapSize, (HeapNode){0, 0, dist[0]});

    while (heapSize > 0)
    {
        HeapNode cur = heapPop(heap, &heapSize);
        int idx = (cur.r * n) + cur.c;

        if (visited[idx])
        {
            continue;
        }

        visited[idx] = true;

        if (cur.r == n - 1 && cur.c == n - 1)
        {
            retVal = cur.safe;
            break;
        }

        for (int d = 0; d < 4; d++)
        {
            int nr = cur.r + dirs[d];
            int nc = cur.c + dirs[d + 1];

            if (nr >= 0 && nr < n && nc >= 0 && nc < n)
            {
                int nextIdx = (nr * n) + nc;

                if (!visited[nextIdx])
                {
                    int nextSafe = cur.safe < dist[nextIdx] ? cur.safe : dist[nextIdx];

                    heapPush(heap, &heapSize, (HeapNode){nr, nc, nextSafe});
                }
            }
        }
    }

    free(dist);
    free(queue);
    free(visited);
    free(heap);

    return retVal;
}