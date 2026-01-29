# Wyniki badań równoległości

Data pomiaru: 29 stycznia 2026

Metodologia:
- Obliczenia: metoda prostokątów (wysokość = średnia wartości funkcji na przedziale).
- Metody wykonania:
  - `Sekwencyjnie` — wykonywane tylko dla stopnia równoległości = 1.
  - `TPL` — `Parallel.For` (ThreadPool, `MaxDegreeOfParallelism` ustawione zgodnie ze stopniem równoległości).
  - `new Thread` — ręczne tworzenie wątków (`new Thread()`), statyczny podział pracy.
- Mierzono czas za pomocą `Stopwatch` — wartości podane w nanosekundach.
- W testach użyto wartości `Environment.ProcessorCount = 20`

---

## NormalIntegral (3x^3 - 2x + 5) [0..10]

| Stopień równoległości | Metoda      | Czas (ns)     | Wartość przybliżona |
|-----------------------|-------------|---------------|---------------------|
| 1                     | Sekwencyjnie| 3 676 000     | 7 450.0075          |
| 2                     | TPL         | 5 184 500     | 7 450.0075          |
| 2                     | new Thread  | 11 782 200    | 7 450.0075          |
| 4                     | TPL         | 140 500       | 7 450.0075          |
| 4                     | new Thread  | 49 086 400    | 7 450.0075          |
| 8                     | TPL         | 254 900       | 7 450.0075          |
| 8                     | new Thread  | 114 673 500   | 7 450.0075          |
| 20                    | TPL         | 85 400        | 7 450.0075          |
| 20                    | new Thread  | 261 026 900   | 7 450.0075          |

### Wnioski (NormalIntegral)
- Wartości przybliżone są identyczne → poprawność obliczeń.
- `TPL` osiąga najlepsze czasy dla większych stopni równoległości (4, 8, 20); najkrótszy czas przy 20.
- `new Thread()` ponosi znaczący narzut (tworzenie/łączenie wątków) — dramatyczne pogorszenie przy większej liczbie wątków.
- Sekwencyjny pomiar (1) pokazuje bazowy czas z minimalnym narzutem.

---

## NaturalIntegral (ln(x+1)) [0..20]

| Stopień równoległości | Metoda      | Czas (ns)     | Wartość przybliżona |
|-----------------------|-------------|---------------|---------------------|
| 1                     | Sekwencyjnie| 205 700       | 43.935              |
| 2                     | TPL         | 181 900       | 43.935              |
| 2                     | new Thread  | 29 947 300    | 43.935              |
| 4                     | TPL         | 169 600       | 43.935              |
| 4                     | new Thread  | 39 419 600    | 43.935              |
| 8                     | TPL         | 288 100       | 43.935              |
| 8                     | new Thread  | 112 027 000   | 43.935              |
| 20                    | TPL         | 251 100       | 43.935              |
| 20                    | new Thread  | 269 291 800   | 43.935              |

### Wnioski (NaturalIntegral)
- Dla lekkiego obciążenia narzut związany z zarządzaniem wątkami przeważa zysk → `Sekwencyjnie` lub umiarkowane `TPL` są lepsze.
- `TPL` stabilne i szybkie; `new Thread()` bardzo kosztowne dla krótkich zadań.

---

## TrigonometricIntegral (sin·cos·sqrt(x)) [0..200000]

| Stopień równoległości | Metoda      | Czas (ns)      | Wartość przybliżona |
|-----------------------|-------------|----------------|---------------------|
| 1                     | Sekwencyjnie| 502 918 000    | -110.5474           |
| 2                     | TPL         | 277 225 600    | -110.5474           |
| 2                     | new Thread  | 324 479 400    | -110.5474           |
| 4                     | TPL         | 137 383 800    | -110.5474           |
| 4                     | new Thread  | 219 629 200    | -110.5474           |
| 8                     | TPL         | 159 364 500    | -110.5474           |
| 8                     | new Thread  | 421 172 300    | -110.5474           |
| 20                    | TPL         | 286 378 100    | -110.5474           |
| 20                    | new Thread  | 601 221 300    | -110.5474           |

### Wnioski (TrigonometricIntegral)
- Obciążające obliczeniowo zadanie; widoczna korzyść z równoległości (1 → 2 → 4 - maleje czas).
- Optimum występuje przy pewnej liczbie wątków (tu ~4), dalsze zwiększanie (8, 20) może pogarszać wynik z powodu przełączeń kontekstu i cache.
- `TPL` generalnie lepsze od `new Thread()`; ręczne wątki słabiej się skalują przy wysokim thread count.

---

# Ogólne wnioski
- Szybsze obliczenia wykonuje `Parallel.For` (TPL/ThreadPool) od ręcznego tworzenia wątków (`new Thread()`). TPL oferuje niższy narzut i lepsze wykorzystanie istniejących zasobów.
- Dla krótkich zadań sekwencyjnych (`NaturalIntegral`) metoda sekwencyjna może być najszybsza; równoległość ma sens przy większym nakładzie obliczeniowym.
- Optymalny stopień równoległości zależy od charakteru zadania i sprzętu — dobrym punktem wyjścia jest liczba rdzeni (lub `Environment.ProcessorCount`, który zwraca liczbę procesorów logicznych).