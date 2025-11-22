import { motion } from "framer-motion";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import LayeredTextDemo from "@/components/animation-comps/layeredTxtAnimation";
import { MovingLinesBackground } from "@/components/ui/movinglines-background";
import { Check } from "lucide-react";
import { ModeToggle } from "@/components/theming/mode-toggle";
import { Link } from "react-router-dom";

export default function LandingPage() {
  return (
    <div className="min-h-screen bg-gray-50 text-gray-900 dark:bg-slate-950 dark:text-gray-50 overflow-x-hidden">
      {/* Navbar */}
      <nav className="w-full flex items-center justify-between px-8 py-4 shadow-sm bg-white dark:bg-slate-950 sticky top-0 z-50">
        <h1 className="text-xl sm:text-2xl font-bold tracking-tight"><span className="text-green-600">Gseven</span> Technologies</h1>
        <div className="flex items-center gap-1.5 sm:gap-3">
        <Button variant="ghost" className="px-3 hover:bg-transparent hover:bg-linear-to-r hover:from-green-600 hover:to-teal-500 transition-all duration-300" asChild>
          <Link to="/login">Login</Link>
        </Button>
        
        <Button className="px-3 text-gray-100 bg-linear-to-r from-indigo-500 to-purple-600 hover:from-indigo-600 hover:to-purple-700 transition-all duration-300 border-0" asChild>
          <Link to="/signup">Sign Up</Link>
        </Button>
        <ModeToggle/>
        </div>
      </nav>

      {/* Background Wrapper */}
      <MovingLinesBackground direction="left" className="w-full min-h-screen">
        {/* Hero Section */}
        <section className="w-full flex flex-col md:flex-row items-center justify-between px-10 py-20">
          <motion.div
            initial={{ opacity: 0, y: 40 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.6 }}
            className="max-w-xl"
          >
            <div className="mb-4">
              <LayeredTextDemo />
            </div>
            <p className="text-lg text-gray-600 mb-6">
              Track progress, manage clients, update project details, monitor payments and stay organised.
            </p>
            <div className="flex gap-4">
              <Button className="px-6 py-3 text-gray-50 text-lg bg-linear-to-b from-indigo-500 to-purple-600 hover:from-indigo-600 hover:to-purple-700 transition-all duration-300 border-0" asChild>
                <Link to="/signup">Get Started</Link>
              </Button>
              <Button variant="link" className="px-6 py-3 text-lg" asChild>
                <Link to="/login">Go to Dashboard</Link>
              </Button>
            </div>
          </motion.div>

          <div className="overflow-hidden">
            <motion.img
              animate={{ rotate: 360 }}
              transition={{ duration: 4, repeat: Infinity, ease: "linear" }}
              src="/settings.png"
              alt="spinning-settings"
              className="w-56 mt-10 md:mt-0"
            />
          </div>
        </section>

        {/* Stats Section */}
        <section className="py-16">
          <div className="grid grid-cols-1 md:grid-cols-3 gap-8 px-10">
            {[
              { label: "Projects Tracked", value: "120+" },
              { label: "Clients Managed", value: "60+" },
              { label: "Active Employees", value: "15+" },
            ].map((stat, i) => (
              <motion.div
                key={i}
                  initial={{ opacity: 0, y: 20 }}
                  whileInView={{ opacity: 1, y: 0 }}
                  viewport={{ once: true, amount: 0.2 }}
                  transition={{ duration: 0.4, delay: i * 0.15 }}
              >
                <Card className="shadow-md">
                  <CardContent className="p-6 text-center">
                    <h3 className="text-4xl font-bold mb-2">{stat.value}</h3>
                    <p className="text-gray-600 dark:text-primary">{stat.label}</p>
                  </CardContent>
                </Card>
              </motion.div>
            ))}
          </div>
        </section>

{/* Feature Highlight Section */}
<section className="flex flex-col md:flex-row items-center justify-between px-10 py-20 gap-10">
  
  <motion.img
    initial={{ opacity: 0, x: -40 }}
    whileInView={{ opacity: 1, x: 0 }}
    viewport={{ once: true, amount: 0.2 }}
    transition={{ duration: 0.6 }}
    src="/feature-section.png"
    className="w-full md:w-1/3 object-contain rounded-2xl"
    alt="Feature"
  />

  <motion.div
    initial={{ opacity: 0, x: 40 }}
    whileInView={{ opacity: 1, x: 0 }}
    viewport={{ once: true, amount: 0.2 }}
    transition={{ duration: 0.6 }}
    className="max-w-2xl"
  >
    <h2 className="text-3xl font-bold mb-4">Everything You Need to Run Your Projects Efficiently</h2>

    <p className="text-gray-600 dark:text-gray-300 mb-6">
      Stay organised with tools designed to manage projects, clients, payments,
      and website services — all in one dashboard.
    </p>

    <ul className="space-y-3 text-gray-700 dark:text-gray-400">
      <li><Check className="inline-block w-5 h-5"/> Manage all projects in one place</li>
      <li><Check className="inline-block w-5 h-5"/> Track client details and service history</li>
      <li><Check className="inline-block w-5 h-5"/> Monitor payments and upcoming renewals</li>
      <li><Check className="inline-block w-5 h-5"/> Stay updated with smart reminders</li>
    </ul>
  </motion.div>

</section>

      </MovingLinesBackground>

      {/* Login Modal (Example UI Only) */}
      <div className="hidden" id="login-modal">
        <div className="fixed inset-0 bg-black/40 flex items-center justify-center z-50">
          <Card className="w-96 p-6">
            <h3 className="text-xl font-bold mb-4">Login</h3>
            <input
              type="email"
              placeholder="Email"
              className="w-full border p-2 rounded mb-3"
            />
            <input
              type="password"
              placeholder="Password"
              className="w-full border p-2 rounded mb-4"
            />
            <Button className="w-full">Login</Button>
          </Card>
        </div>
      </div>
    </div>
  );
}
