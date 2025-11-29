# Fireworks Library Performance Report

This document summarizes stopwatch-based performance measurements taken before and after core optimizations were applied to the Fireworks rendering and physics update system.  
Both Debug and Release configurations were benchmarked using the same hardware, same test harness, and identical particle counts.

---

## Performance Comparison

### **Before Optimizations**

- 5 fireworks: Debug = 253 ms, Release = 148 ms  
- 10 fireworks: Debug = 495 ms, Release = 245 ms  
- 20 fireworks: Debug = 993 ms, Release = 501 ms  
- 50 fireworks: Debug = 2697 ms, Release = 1492 ms  
- 100 fireworks: Debug = 6090 ms, Release = 3608 ms

---

### **After Optimizations**

- 5 fireworks: Debug = 247 ms, Release = 112 ms  
- 10 fireworks: Debug = 492 ms, Release = 71 ms  
- 20 fireworks: Debug = 1096 ms, Release = 102 ms  
- 50 fireworks: Debug = 2735 ms, Release = 239 ms  
- 100 fireworks: Debug = 5428 ms, Release = 643 ms  

---

## Results Summary

The optimizations significantly improved performance in Release builds, especially with larger numbers of fireworks. Creating circles once, caching trigonometric values, and updating vertices in place reduced allocations and repeated calculations per frame. Debug build times improved slightly, but the effect is smaller due to additional runtime checks in Debug mode.