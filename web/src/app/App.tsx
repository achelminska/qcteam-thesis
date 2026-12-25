import { Navigate, Outlet, Route, Routes } from 'react-router-dom'
import { useAuth } from '../features/auth/auth'
import Layout from './Layout'
import CategoriesPage from '../features/categories/CategoriesPage'
import CategorySpecificationsPage from '../features/categories/CategorySpecificationsPage'
import DefectTypesPage from '../features/defect-types/DefectTypesPage'
import DictionariesPage from '../features/dictionaries/DictionariesPage'
import LoginPage from '../features/auth/LoginPage'
import ProductPage from '../features/products/ProductPage'
import ProductsPage from '../features/products/ProductsPage'
import TemporarySpecsPage from '../features/temporary-specs/TemporarySpecsPage'
import SuppliersPage from '../features/suppliers/SuppliersPage'
import InspectionTypesPage from '../features/inspection-types/InspectionTypesPage'
import FormsPage from '../features/forms/FormsPage'
import InspectionPage from '../features/inspections/InspectionPage'
import InspectionsPage from '../features/inspections/InspectionsPage'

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
          <Route path="/categories/:id/specifications" element={<CategorySpecificationsPage />} />
          <Route path="/defect-types" element={<DefectTypesPage />} />
          <Route path="/dictionaries" element={<DictionariesPage />} />
          <Route path="/temporary-specs" element={<TemporarySpecsPage />} />
          <Route path="/products" element={<ProductsPage />} />
          <Route path="/products/new" element={<ProductPage />} />
          <Route path="/products/:id" element={<ProductPage />} />
          <Route path="/suppliers" element={<SuppliersPage />} />
          <Route path="/inspections" element={<InspectionsPage />} />
          <Route path="/inspections/:id" element={<InspectionPage />} />
          <Route path="/inspection-types" element={<InspectionTypesPage />} />
          <Route path="/forms" element={<FormsPage />} />
          <Route path="*" element={<Navigate to="/products" replace />} />
        </Route>
      </Route>
    </Routes>
  )
}
