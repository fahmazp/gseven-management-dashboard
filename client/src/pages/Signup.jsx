import { motion } from "framer-motion";
import { Button } from "@/components/ui/button";

export default function Signup() {
  return (
    <div className="relative min-h-screen flex items-center justify-center px-4 overflow-hidden">

      <img
        src="/bg/Gradient-2.svg"
        alt="top-purple blob"
        className="absolute top-0 left-0 w-40 h-40 sm:w-96 sm:h-96 opacity-60 dark:opacity-20 transform -translate-x-1/2 -translate-y-1/2 blur-xl pointer-events-none z-10"
      />
      <img
        src="/bg/Gradient.svg"
        alt="top-red blob"
        className="absolute top-10 right-1/3 w-40 h-4w-40 opacity-60 transform translate-x-1/2 -translate-y-1/2 rotate-90 blur-xl pointer-events-none z-10"
      />
      <img
        src="/bg/Gradient.svg"
        alt="bottom-purple blob"
        className="absolute bottom-50 left-2 sm:bottom-24 sm:left-1/2 w-52 h-5w-52 opacity-40 transform -translate-x-1/2 translate-y-1/2 rotate-180 blur-2xl pointer-events-none z-10"
      />
      <img
        src="/bg/Gradient-2.svg"
        alt="bottom-red blob"
        className="absolute bottom-0 right-0 w-48 h-48 lg:w-48 lg:h-48 opacity-60 transform translate-x-1/2 translate-y-1/2 rotate-270 pointer-events-none z-10"
      />

      <motion.div
        initial={{ opacity: 0, scale: 0.9, y: 20 }}
        animate={{ opacity: 1, scale: 1, y: 0 }}
        transition={{
          duration: 0.4,
          ease: "easeOut",
        }} 
        className="w-full max-w-md bg-white dark:bg-slate-950 drop-shadow-2xl rounded-xl p-8 z-50">
        <h2 className="text-2xl font-bold text-center">Get Started!</h2>
        <p className="text-sm mb-3 text-center">Create an account to begin</p>
        <input
          type="text"
          placeholder="Full Name"
          className="w-full border text-sm p-2 rounded mb-4"
        />

        <input
          type="email"
          placeholder="Email"
          className="w-full border text-sm p-2 rounded mb-4"
        />

        <input
          type="password"
          placeholder="Password"
          className="w-full border text-sm p-2 rounded mb-6"
        />

        <Button className="w-full">Create Account</Button>

        <p className="text-sm text-gray-600 dark:text-gray-400 mt-4 text-center">
          Already have an account?{" "}
          <a href="/login" className="text-green-600 font-semibold">
            Login
          </a>
        </p>
      </motion.div>

    </div>
  );
}
