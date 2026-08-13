import type { Metadata } from "next";
import "./globals.css";
import Sidebar from "@/components/Sidebar";
import AuthGate from "@/components/AuthGate";

// Font stacks are declared in globals.css as CSS custom properties backed by
// system/web-safe fonts, so the build never depends on fetching fonts.googleapis.com.
// If you want the original IBM Plex / Source Serif look, install next/font/local
// with self-hosted woff2 files, or restore next/font/google when you have
// network access to Google Fonts at build time.

export const metadata: Metadata = {
  title: "The Register — Assignment Ledger",
  description: "A gradebook-style front end for the Assignment Management API.",
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="en">
      <body className="antialiased">
        <AuthGate>
          <div className="flex min-h-screen">
            <Sidebar />
            <main className="flex-1 min-w-0">{children}</main>
          </div>
        </AuthGate>
      </body>
    </html>
  );
}
