"use client";

import { LayeredText } from "@/components/ui/layered-text";

export default function LayeredTextDemo() {
  return (
    <div className="relative w-full rounded">
      <LayeredText
        text="Manage Projects & Employees in One Smart Dashboard"
        className="text-2xl sm:text-2xl lg:text-5xl font-bold leading-snug text-black dark:text-white [--stroke-color:#FFFFFF] dark:[--stroke-color:#000000]"
        layers={["#15803d", "#16a34a", "#84CC16"]}
        offsetX={2}
        offsetY={2}
        strokeWidth={2}
        animate
      />
    </div>
  );
}