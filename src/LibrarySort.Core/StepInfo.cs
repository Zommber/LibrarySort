namespace LibrarySort.Core;

/// <summary>Instantánea del estante, usada por el visualizador paso a paso.</summary>
/// <param name="Message">Descripción de lo ocurrido en este paso.</param>
/// <param name="Cells">Valores de las celdas (solo son válidos donde Used es true).</param>
/// <param name="Used">Indica qué celdas están ocupadas (false = hueco).</param>
/// <param name="Highlight">Celda recién insertada, o -1 si no aplica.</param>
/// <param name="IsRebalance">True si el paso es un rebalanceo.</param>
/// <param name="Round">Número de ronda (1, 2, 3...).</param>
public sealed record StepInfo<T>(string Message, T[] Cells, bool[] Used, int Highlight, bool IsRebalance, int Round);
