import { Navigate, Outlet, Route, Routes } from 'react-router-dom'
import { useAuth } from './auth'
import Layout from './Layout'
import CategoriesPage from './pages/CategoriesPage'
import DefectTypesPage from './pages/DefectTypesPage'
import DictionariesPage from './pages/DictionariesPage'
import LoginPage from './pages/LoginPage'
import ProductPage from './pages/ProductPage'
import ProductsPage from './pages/ProductsPage'
import TemporarySpecsPage from './pages/TemporarySpecsPage'
import SuppliersPage from './pages/SuppliersPage'

// Wszystko poza logowaniem jest dostępne tylko po zalogowaniu.
function RequireAuth() {
  const { isLoggedIn } = useAuth()
  return isLoggedIn ? <Outlet /> : <Navigate to="/login" replace />
}

export default function App() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route element={<RequireAuth />}>
        <Route element={<Layout />}>
          <Route path="/categories" element={<CategoriesPage />} />
          <Route path="/defect-types" element={<DefectTypesPage />} />
          <Route path="/dictionaries" element={<DictionariesPage />} />
          <Route path="/temporary-specs" element={<TemporarySpecsPage />} />
          <Route path="/products" element={<ProductsPage />} />
          <Route path="/products/new" element={<ProductPage />} />
          <Route path="/products/:id" element={<ProductPage />} />
          <Route path="/suppliers" element={<SuppliersPage />} />
          <Route path="*" element={<Navigate to="/products" replace />} />
        </Route>
      </Route>
    </Routes>
  )
}
