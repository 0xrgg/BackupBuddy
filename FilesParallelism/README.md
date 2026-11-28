A simple project from early 2026 - experimenting with parallelism IO operations to speed up archiving a source directory to destination.

A file tree is built via directory recursion and then mirrored to the destination (provided the destination does not exist or the source is newer than the destination - to avoid unnecessary disk read/writes).

I originally created a bash script which did this in around 2019, then rewrote it in C# sometime later but it was not optimised and resulted in long completion times.
This version aims to reduce these times, especially on mechanical drives by using parallelism and task pool to try speed up the IO operations while avoiding locks/exhausation.
After testing the optimal parallel count seems to be between 4-8 with anything above providing diminishing returns on throughput. 