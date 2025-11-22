import { BrowserRouter, Routes, Route } from "react-router-dom";
import SharedLayout from "@/components/layout/SharedLayout";
import AddClient from "@/pages/AddClient";
import ClientsList from "@/pages/ClientsList";
import Dashboard from "@/pages/Dashboard";
import LandingPage from "@/pages/LandingPage";
import ProjectsList from "@/pages/ProjectsList";
import Login from "@/pages/Login";
import Signup from "@/pages/Signup";


export default function AppRouter() {
  return (
    <BrowserRouter>
    <SharedLayout>
      <Routes>
        <Route path="/" element={<LandingPage />} />
        <Route path="/login" element={<Login />} />
        <Route path="/signup" element={<Signup />} />

        <Route path="/dashboard" element={<Dashboard />} />
        <Route path="/clients" element={<ClientsList />} />
        <Route path="/clients/add" element={<AddClient />} />
        <Route path="/projects" element={<ProjectsList />} />
      </Routes>
      </SharedLayout>
    </BrowserRouter>
  );
}
