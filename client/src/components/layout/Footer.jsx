import { FacebookIcon, InstagramIcon, LinkedinIcon } from "lucide-react";

;

export default function Footer() {
  return (
    <footer className="w-full bg-gray-900 text-gray-300 py-10 border-t border-gray-800">
      <div className="max-w-7xl mx-auto px-6 grid grid-cols-1 md:grid-cols-3 gap-10">
        {/* Brand Section */}
        <div>
          <h2 className="text-2xl font-bold text-white tracking-tight mb-3">
            Gseven <span className="text-green-500">Technologies</span>
          </h2>
          <p className="text-gray-400 text-sm leading-relaxed">
            Empowering teams with smart project and client management tools.
            Stay organised. Stay ahead.
          </p>
        </div>

        {/* Links Section */}
        <div className="flex flex-col gap-2 text-sm">
          <h3 className="text-white font-semibold mb-2">Quick Links</h3>
          <a href="/" className="hover:text-green-400 transition-colors">Home</a>
          <a href="#" className="hover:text-green-400 transition-colors">Employees</a>
          <a href="#" className="hover:text-green-400 transition-colors">Projects</a>
          <a href="#" className="hover:text-green-400 transition-colors">Clients</a>
        </div>

        {/* Social Section */}
        <div>
          <h3 className="text-white font-semibold mb-3">Connect With Us</h3>
          <div className="flex gap-4 text-xl">
            <a href="#" className="hover:text-green-400 transition-colors"><InstagramIcon /></a>
            <a href="#" className="hover:text-green-400 transition-colors"><FacebookIcon /></a>
            <a href="#" className="hover:text-green-400 transition-colors"><LinkedinIcon /></a>
          </div>
        </div>
      </div>

      <div className="mt-10 text-center border-t border-gray-800 pt-6 text-xs text-gray-500">
        © {new Date().getFullYear()} Gseven Technologies. All rights reserved.
      </div>
    </footer>
  );
}
