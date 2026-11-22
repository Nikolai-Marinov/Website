import express from "express";
import cors from "cors";
import pg from "pg";
import bcrypt from "bcrypt";

const app = express();
app.use(cors());          // lets the React dev server (Vite: localhost:5173) call this API
app.use(express.json());  // parses JSON request bodies

// ---- CHANGE THESE to match your PostgreSQL setup ----
const pool = new pg.Pool({
  host: "localhost",
  port: 5432,
  user: "postgres",
  password: "1234",
  database: "Proekt_Database",
});

// REGISTER: saves a new parent (password is hashed, never stored as plain text)
app.post("/api/register", async (req, res) => {
  const { email, password } = req.body;

  if (!email || !password) {
    return res.status(400).json({ error: "Email and password are required." });
  }

  try {
    const hash = await bcrypt.hash(password, 10);
    const result = await pool.query(
      `INSERT INTO parents (email, password)
       VALUES ($1, $2)
       RETURNING parent_id, email`,
      [email, hash]
    );
    res.status(201).json(result.rows[0]);
  } catch (err) {
    if (err.code === "23505") {
      // unique violation on email
      return res.status(409).json({ error: "This email is already registered." });
    }
    console.error(err);
    res.status(500).json({ error: "Server error." });
  }
});

// LOGIN: checks email + password against the database
app.post("/api/login", async (req, res) => {
  const { email, password } = req.body;

  if (!email || !password) {
    return res.status(400).json({ error: "Email and password are required." });
  }

  try {
    const result = await pool.query(
      "SELECT parent_id, email, password FROM parents WHERE email = $1",
      [email]
    );

    const parent = result.rows[0];
    const ok = parent && (await bcrypt.compare(password, parent.password));

    if (!ok) {
      return res.status(401).json({ error: "Wrong email or password." });
    }

    res.json({ parent_id: parent.parent_id, email: parent.email });
  } catch (err) {
    console.error(err);
    res.status(500).json({ error: "Server error." });
  }
});

app.listen(3001, () => console.log("API running on http://localhost:3001"));
