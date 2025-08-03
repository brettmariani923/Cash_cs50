#include <cs50.h>
#include <stdio.h>

int main(void)
{
    int value = 0;
    int remainder = 0;
    int change;
    do
    {
        change = get_int("Change owed");
    }
    while (change < 0);

    value += change / 25;
    remainder = change % 25;

    value += remainder / 10;
    remainder = remainder % 10;

    value += remainder / 5;
    remainder = remainder % 5;

    value += remainder / 1;
    remainder = remainder % 1;

    printf("%i\n", value);
}
