import { Link, Route, Routes } from "react-router-dom";
import Dashboard from "./dashboard";
import Login from "./login";
import ProtectedRoute from "./protectedRoute";
function Launcher() 
{
    return (<>
                 <Link to={"/home"}>Home</Link>  { " | "}
                 <Link to={"/about"}>About Us</Link>  { " | "}
                 <Link to={"/contact"}>Contact Us</Link> { " | "}
                 <hr></hr>
                 <Routes>
                    <Route path="/" element={<ProtectedRoute>
                                                    <Dashboard/>
                                            </ProtectedRoute>}/>
                    <Route path="/login" element={<Login/>}/>
                    <Route path="/home" element={<ProtectedRoute>
                                                    <Dashboard/>
                                            </ProtectedRoute>}/>
                    <Route path="/about" element={<h1>About us</h1>}/>
                    <Route path="/contact" element={<h1>Contact!</h1>}/>
                    <Route path="*" element={<h1>Not Found</h1>}/>
                 </Routes> 
            </>);
}

export default Launcher;